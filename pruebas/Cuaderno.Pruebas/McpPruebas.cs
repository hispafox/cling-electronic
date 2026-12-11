using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Cuaderno.Pruebas;

/// <summary>La aplicación vista por Claude: un cliente MCP de verdad contra la API en memoria.</summary>
public class McpPruebas : PruebaDeApi, IAsyncLifetime
{
    private McpClient claude = null!;

    public async Task InitializeAsync()
    {
        claude = await McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri("http://localhost/mcp") }, cliente));
        await Importar(Matriz);
    }

    public async Task DisposeAsync() => await claude.DisposeAsync();

    private async Task<CallToolResult> Llamar(string herramienta, object datos) =>
        await claude.CallToolAsync(herramienta, JsonSerializer.SerializeToElement(datos).EnumerateObject()
            .ToDictionary(d => d.Name, d => (object?)d.Value));

    private static string Texto(CallToolResult resultado) => Assert.IsType<TextContentBlock>(Assert.Single(resultado.Content)).Text;

    private async Task<JsonElement> Pedir(string herramienta, object datos)
    {
        var resultado = await Llamar(herramienta, datos);
        Assert.False(resultado.IsError ?? false, Texto(resultado));
        return JsonDocument.Parse(Texto(resultado)).RootElement;
    }

    private async Task<string> Rechazo(string herramienta, object datos)
    {
        var resultado = await Llamar(herramienta, datos);
        Assert.True(resultado.IsError);
        return Texto(resultado);
    }

    [Fact]
    public async Task Ofrece_sus_herramientas_explicadas_y_ninguna_decide_un_hallazgo()
    {
        var herramientas = await claude.ListToolsAsync();

        Assert.Equal(
            ["anotar_ensayo", "apuntar_hallazgo", "cambiar_cobertura", "ficha", "hallazgos", "nuevo_ensayo", "productos", "requisitos"],
            herramientas.Select(h => h.Name).Order());
        Assert.All(herramientas, h => Assert.NotEmpty(h.Description));
        // La API de Claude no admite tildes ni eñes en los nombres de los datos.
        Assert.All(
            herramientas.SelectMany(h => h.JsonSchema.GetProperty("properties").EnumerateObject()),
            dato => Assert.Matches("^[a-zA-Z0-9_.-]{1,64}$", dato.Name));
        Assert.Contains("lo hace una persona", claude.ServerInstructions);
    }

    [Fact]
    public async Task Busca_un_producto_sin_mirar_las_mayúsculas()
    {
        var producto = Assert.Single((await Pedir("productos", new { buscar = "TOSTADORA" })).EnumerateArray());

        Assert.Equal("P-101", producto.GetProperty("codigo").GetString());
        Assert.Equal([15, 8, 3, 4], Cifras(producto.GetProperty("recuento")));
    }

    [Fact]
    public async Task Dice_qué_requisitos_están_sin_ensayo()
    {
        var lista = await Pedir("requisitos", new { producto = "P-101", cobertura = "SinEnsayo" });

        Assert.Equal(["R-05", "R-06", "R-11", "R-14"], lista.GetProperty("requisitos").EnumerateArray().Select(r => r.GetProperty("numero").GetString()));
        Assert.Equal([15, 8, 3, 4], Cifras(lista.GetProperty("recuento")));
    }

    [Fact]
    public async Task Cierra_un_hueco_de_principio_a_fin()
    {
        var ficha = await Pedir("nuevo_ensayo", new { producto = "P-101", requisito = "R-05", metodo = "La luz se enciende, a 207 V y a 253 V" });
        var ensayo = Assert.Single(ficha.GetProperty("ensayos").EnumerateArray()).GetProperty("id").GetInt32();
        await Pedir("cambiar_cobertura", new { producto = "P-101", requisito = "R-05", cobertura = "ConEnsayo" });
        await Pedir("anotar_ensayo", new { producto = "P-101", requisito = "R-05", ensayo, resultado = "Cumple", fecha = "2026-12-11", evidencia = "informe-05.pdf" });

        var guardada = await Leer($"{P101}/requisitos/R-05");

        Assert.Equal("ConEnsayo", guardada.GetProperty("cobertura").GetString());
        Assert.Equal("Cumple", guardada.GetProperty("resultado").GetString());
        Assert.Equal("informe-05.pdf", guardada.GetProperty("ensayos")[0].GetProperty("evidencia").GetString());
    }

    [Fact]
    public async Task Una_regla_se_rechaza_con_su_motivo_y_no_se_guarda_nada()
    {
        var motivo = await Rechazo("cambiar_cobertura", new { producto = "P-101", requisito = "R-05", cobertura = "ConEnsayo" });

        Assert.Equal("R-05 no tiene ningún ensayo. Añade uno antes de marcarlo como «Con ensayo».", motivo);
        Assert.Equal("SinEnsayo", (await Leer($"{P101}/requisitos/R-05")).GetProperty("cobertura").GetString());
    }

    [Fact]
    public async Task Apunta_un_hallazgo_y_queda_sin_decidir()
    {
        var apuntado = await Pedir("apuntar_hallazgo", new
        {
            producto = "P-101", frase = "La luz no tiene color", tipo = "Hueco", gravedad = "Observacion", donde = "diseño, 2.2",
            queSeVe = "No dice de qué color es.", pregunta = "¿De qué color?", requisito = "R-05",
        });

        Assert.Equal("H-09", apuntado.GetProperty("numero").GetString());
        Assert.Contains(
            (await Pedir("hallazgos", new { producto = "P-101", soloSinDecidir = true })).EnumerateArray(),
            h => h.GetProperty("numero").GetString() == "H-09" && h.GetProperty("decision").ValueKind == JsonValueKind.Null);
    }

    [Theory]
    [InlineData("requisitos")]
    [InlineData("hallazgos")]
    public async Task Si_el_producto_no_existe_lo_dice(string herramienta) =>
        Assert.Contains("No hay ningún producto con el código P-999.", await Rechazo(herramienta, new { producto = "P-999" }));

    [Fact]
    public async Task Si_el_requisito_o_el_ensayo_no_existen_lo_dice()
    {
        Assert.Contains("No hay ningún requisito R-99 en el producto P-101.", await Rechazo("ficha", new { producto = "P-101", requisito = "R-99" }));
        Assert.Contains(
            "R-07 no tiene ningún ensayo con el id 9999.",
            await Rechazo("anotar_ensayo", new { producto = "P-101", requisito = "R-07", ensayo = 9999, resultado = "Cumple" }));
    }
}
