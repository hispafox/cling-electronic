using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Cuaderno.Pruebas;

public class HallazgosPruebas : PruebaDeApi
{
    private static readonly Dictionary<string, string?> Completo = new()
    {
        ["frase"] = "La luz de aviso no tiene resistencia",
        ["tipo"] = "Hueco",
        ["gravedad"] = "Corregir",
        ["donde"] = "diseño, 6.3",
        ["queSeVe"] = "H1 va directa a la salida del microcontrolador.",
        ["pregunta"] = "¿Qué resistencia lleva H1?",
        ["requisito"] = "R-05",
    };

    private Task<HttpResponseMessage> Apuntar(Dictionary<string, string?> hallazgo) =>
        cliente.PostAsJsonAsync($"{P101}/hallazgos", hallazgo);

    private async Task<JsonElement> Buscar(string numero) =>
        (await Leer($"{P101}/hallazgos")).EnumerateArray().Single(h => h.GetProperty("numero").GetString() == numero);

    private async Task<HttpResponseMessage> Decidir(string numero, string? decision, string? persona) =>
        await cliente.PutAsJsonAsync(
            $"/api/hallazgos/{(await Buscar(numero)).GetProperty("id").GetInt32()}/decision", new { decision, persona });

    [Fact]
    public async Task Un_hallazgo_nuevo_guarda_todos_sus_datos_y_sale_en_la_ficha_de_su_requisito()
    {
        await Importar(Matriz);

        var respuesta = await Apuntar(Completo);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var guardado = await Buscar("H-09");
        Assert.All(Completo, dato => Assert.Equal(dato.Value, guardado.GetProperty(dato.Key).GetString()));
        var ficha = await Leer($"{P101}/requisitos/R-05");
        Assert.Equal("H-09", Assert.Single(ficha.GetProperty("hallazgosAbiertos").EnumerateArray()).GetProperty("numero").GetString());
    }

    [Fact]
    public async Task RN_01_cada_hallazgo_lleva_el_numero_siguiente()
    {
        var sinRequisito = new Dictionary<string, string?>(Completo) { ["requisito"] = null };

        await Apuntar(sinRequisito);
        await Apuntar(new(sinRequisito) { ["gravedad"] = "Bloquea" });

        var numeros = (await Leer($"{P101}/hallazgos")).EnumerateArray().Select(h => h.GetProperty("numero").GetString()!);
        Assert.Equal(["H-01", "H-02", "H-10", "H-03", "H-04", "H-05", "H-06", "H-09", "H-07", "H-08"], numeros);
    }

    [Theory]
    [InlineData("frase", " ", "Escribe el hallazgo en una frase.")]
    [InlineData("tipo", null, "Elige el tipo de hallazgo.")]
    [InlineData("gravedad", null, "Elige la gravedad.")]
    [InlineData("donde", "", "Escribe dónde está: el documento y la sección.")]
    [InlineData("queSeVe", "", "Escribe qué se ve.")]
    [InlineData("pregunta", null, "Escribe una pregunta para el equipo.")]
    [InlineData("requisito", "R-99", "R-99 no está entre los requisitos de P-101.")]
    public async Task Un_hallazgo_incompleto_se_rechaza_y_dice_que_falta(string dato, string? valor, string motivo)
    {
        await Importar(Matriz);

        Assert.Equal(motivo, await MotivoDel400(await Apuntar(new(Completo) { [dato] = valor })));
        Assert.Equal(8, (await Leer($"{P101}/hallazgos")).GetArrayLength());
    }

    [Fact]
    public async Task RN_05_decidir_guarda_la_decision_la_persona_y_la_fecha()
    {
        await Importar(Matriz);

        var respuesta = await Decidir("H-04", "Se cambia el diseño", "Ana, electrónica");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var hallazgo = await Buscar("H-04");
        Assert.Equal("Se cambia el diseño", hallazgo.GetProperty("decision").GetString());
        Assert.Equal("Ana, electrónica", hallazgo.GetProperty("decididoPor").GetString());
        Assert.Equal(fabrica.Reloj.GetUtcNow(), hallazgo.GetProperty("decididoEl").GetDateTimeOffset());
        Assert.Empty((await Leer($"{P101}/requisitos/R-08")).GetProperty("hallazgosAbiertos").EnumerateArray());
    }

    [Theory]
    [InlineData("Se acepta", " ", "Escribe quién toma la decisión.")]
    [InlineData("", "Ana, electrónica", "Elige una decisión.")]
    public async Task RN_05_sin_persona_o_sin_decision_se_rechaza(string decision, string persona, string motivo)
    {
        Assert.Equal(motivo, await MotivoDel400(await Decidir("H-01", decision, persona)));
        Assert.Equal(JsonValueKind.Null, (await Buscar("H-01")).GetProperty("decision").ValueKind);
    }

    [Fact]
    public async Task Decidir_un_hallazgo_que_no_existe_da_404() =>
        Assert.Equal(HttpStatusCode.NotFound,
            (await cliente.PutAsJsonAsync("/api/hallazgos/999/decision", new { decision = "Se acepta", persona = "Ana" })).StatusCode);
}
