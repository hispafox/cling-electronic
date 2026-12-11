using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Cuaderno.Pruebas;

public class ApiPruebas : PruebaDeApi
{
    private const string P101 = "/api/proyectos/P-101";

    private static string Matriz => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "matriz.csv"));

    private Task<HttpResponseMessage> Importar(string texto) =>
        cliente.PostAsync($"{P101}/importar", new StringContent(texto, Encoding.UTF8, "text/csv"));

    private Task<JsonElement> Leer(string ruta) => cliente.GetFromJsonAsync<JsonElement>(ruta);

    private static async Task<string> MotivoDel400(HttpResponseMessage respuesta)
    {
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        return (await respuesta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString()!;
    }

    private static int[] Cifras(JsonElement recuento) =>
        [.. new[] { "total", "conEnsayo", "parcial", "sinEnsayo" }.Select(c => recuento.GetProperty(c).GetInt32())];

    private async Task<string[]> Numeros(string filtro = "") =>
        [.. (await Leer($"{P101}/requisitos{filtro}")).GetProperty("requisitos").EnumerateArray()
            .Select(r => r.GetProperty("numero").GetString()!)];

    [Fact]
    public async Task Con_la_matriz_entran_15_requisitos()
    {
        var respuesta = await Importar(Matriz);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var proyecto = Assert.Single((await Leer("/api/proyectos")).EnumerateArray());
        Assert.Equal("P-101", proyecto.GetProperty("codigo").GetString());
        Assert.Equal([15, 8, 3, 4], Cifras(proyecto.GetProperty("recuento")));
        Assert.Equal(Enumerable.Range(1, 15).Select(n => $"R-{n:00}"), await Numeros());
    }

    [Fact]
    public async Task RN_06_con_una_linea_mala_no_entra_ninguno()
    {
        var respuesta = await Importar(Matriz.Replace(";Parcial;Falta probar", ";A medias;Falta probar"));

        var motivo = await MotivoDel400(respuesta);
        Assert.Contains("Línea 9: R-08 tiene un estado que no existe: «A medias»", motivo);
        Assert.Empty(await Numeros());
    }

    [Fact]
    public async Task RN_01_importar_dos_veces_avisa_de_los_repetidos_y_no_duplica()
    {
        await Importar(Matriz);

        var motivo = await MotivoDel400(await Importar(Matriz));

        Assert.Contains("Línea 2: el número R-01 está repetido.", motivo);
        Assert.Contains("Línea 16: el número R-15 está repetido.", motivo);
        Assert.Equal(15, (await Numeros()).Length);
    }

    [Fact]
    public async Task Un_fichero_vacio_da_400() =>
        Assert.Equal("El fichero está vacío.", await MotivoDel400(await Importar("")));

    [Fact]
    public async Task La_lista_se_filtra_por_cobertura_y_por_origen()
    {
        await Importar(Matriz);

        Assert.Equal(["R-05", "R-06", "R-11", "R-14"], await Numeros("?cobertura=SinEnsayo"));
        Assert.Equal(["R-06", "R-07"], await Numeros("?origen=Decisión de diseño"));
        Assert.Equal(["R-11", "R-14"], await Numeros("?cobertura=SinEnsayo&origen=Seguridad"));

        var filtrada = await Leer($"{P101}/requisitos?cobertura=SinEnsayo");
        Assert.Equal([15, 8, 3, 4], Cifras(filtrada.GetProperty("recuento")));
        Assert.Equal(["Decisión de diseño", "Lo pidió el grupo", "Seguridad"],
            filtrada.GetProperty("origenes").EnumerateArray().Select(o => o.GetString()));
    }

    [Fact]
    public async Task La_ficha_trae_sus_ensayos_y_sus_hallazgos_abiertos()
    {
        await Importar(Matriz);

        var ficha = await Leer($"{P101}/requisitos/R-08");

        Assert.Equal("7.2", ficha.GetProperty("seccion").GetString());
        Assert.Equal("Parcial", ficha.GetProperty("cobertura").GetString());
        Assert.Equal("Falta probar el nivel 7 con pan grande", ficha.GetProperty("queFalta").GetString());
        Assert.Equal("Pendiente", ficha.GetProperty("resultado").GetString());
        Assert.Equal("Funcionamiento anormal (fallo del temporizador)",
            Assert.Single(ficha.GetProperty("ensayos").EnumerateArray()).GetProperty("metodo").GetString());
        Assert.Equal("H-04",
            Assert.Single(ficha.GetProperty("hallazgosAbiertos").EnumerateArray()).GetProperty("numero").GetString());
    }

    [Fact]
    public async Task Cerrar_un_hueco_pide_antes_un_ensayo()
    {
        await Importar(Matriz);
        var conEnsayo = new { cobertura = "ConEnsayo", queFalta = "" };

        var motivo = await MotivoDel400(await cliente.PutAsJsonAsync($"{P101}/requisitos/R-05", conEnsayo));
        Assert.Contains("R-05 no tiene ningún ensayo", motivo);

        await cliente.PostAsJsonAsync($"{P101}/requisitos/R-05/ensayos", new { metodo = "Mirar la luz al acabar un ciclo" });
        var respuesta = await cliente.PutAsJsonAsync($"{P101}/requisitos/R-05", conEnsayo);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var lista = await Leer($"{P101}/requisitos");
        Assert.Equal([15, 9, 3, 3], Cifras(lista.GetProperty("recuento")));
    }

    [Fact]
    public async Task Al_anotar_un_ensayo_cambia_el_resultado_del_requisito()
    {
        await Importar(Matriz);
        var ensayo = (await Leer($"{P101}/requisitos/R-08")).GetProperty("ensayos")[0].GetProperty("id").GetInt32();

        var respuesta = await cliente.PutAsJsonAsync($"/api/ensayos/{ensayo}",
            new { resultado = "NoCumple", fecha = "2026-12-11", evidencia = "https://ejemplo.test/acta-12" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var ficha = await Leer($"{P101}/requisitos/R-08");
        Assert.Equal("NoCumple", ficha.GetProperty("resultado").GetString());
        Assert.Equal("2026-12-11", ficha.GetProperty("ensayos")[0].GetProperty("fecha").GetString());
        Assert.Equal("https://ejemplo.test/acta-12", ficha.GetProperty("ensayos")[0].GetProperty("evidencia").GetString());
    }

    [Fact]
    public async Task Los_hallazgos_salen_de_mayor_a_menor_gravedad()
    {
        var hallazgos = (await Leer($"{P101}/hallazgos")).EnumerateArray().ToList();

        Assert.Equal(Enumerable.Range(1, 8).Select(n => $"H-{n:00}"), hallazgos.Select(h => h.GetProperty("numero").GetString()!));
        Assert.Equal(
            ["Bloquea", "Bloquea", "Corregir", "Corregir", "Corregir", "Corregir", "Observacion", "Observacion"],
            hallazgos.Select(h => h.GetProperty("gravedad").GetString()!));
    }

    [Theory]
    [InlineData("/api/proyectos/P-999/requisitos")]
    [InlineData("/api/proyectos/P-999/hallazgos")]
    [InlineData($"{P101}/requisitos/R-99")]
    public async Task Lo_que_no_existe_da_404(string ruta) =>
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync(ruta)).StatusCode);

    [Fact]
    public async Task Anotar_un_ensayo_que_no_existe_da_404() =>
        Assert.Equal(HttpStatusCode.NotFound,
            (await cliente.PutAsJsonAsync("/api/ensayos/999", new { resultado = "Cumple", fecha = "2026-12-11", evidencia = "" })).StatusCode);
}
