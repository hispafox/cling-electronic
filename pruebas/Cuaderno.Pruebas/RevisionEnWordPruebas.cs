using System.Net.Http.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Cuaderno.Pruebas;

/// <summary>Cada prueba descarga el Word, lo vuelve a abrir y lo compara con los datos.</summary>
public class RevisionEnWordPruebas : PruebaDeApi
{
    private async Task<Body> Descargar(string codigo = "P-101")
    {
        var respuesta = await cliente.GetAsync($"/api/proyectos/{codigo}/revision.docx");
        Assert.Equal($"{codigo}-revision.docx", respuesta.Content.Headers.ContentDisposition?.FileName);

        using var documento = WordprocessingDocument.Open(new MemoryStream(await respuesta.Content.ReadAsByteArrayAsync()), false);
        Assert.Empty(new OpenXmlValidator().Validate(documento).Select(error => $"{error.Path?.XPath}: {error.Description}"));
        return (Body)documento.MainDocumentPart!.Document!.Body!.CloneNode(true);
    }

    private static List<string[]> Resumen(Body cuerpo) =>
        [.. Assert.Single(cuerpo.Elements<Table>()).Elements<TableRow>()
            .Select(fila => fila.Elements<TableCell>().Select(celda => celda.InnerText).ToArray())];

    private static List<string> Parrafos(Body cuerpo) => [.. cuerpo.Elements<Paragraph>().Select(p => p.InnerText)];

    [Fact]
    public async Task Empieza_con_el_resumen_de_mayor_a_menor_gravedad()
    {
        var cuerpo = await Descargar();

        var resumen = Resumen(cuerpo);
        Assert.Equal(["N.º", "Hallazgo", "Gravedad", "Decisión"], resumen[0]);
        var hallazgos = (await Leer($"{P101}/hallazgos")).EnumerateArray().ToList();
        Assert.Equal(hallazgos.Select(h => h.GetProperty("numero").GetString()!), resumen.Skip(1).Select(fila => fila[0]));
        Assert.Equal(hallazgos.Select(h => h.GetProperty("frase").GetString()!), resumen.Skip(1).Select(fila => fila[1]));
        Assert.Equal(
            ["Bloquea", "Bloquea", "Corregir", "Corregir", "Corregir", "Corregir", "Observación", "Observación"],
            resumen.Skip(1).Select(fila => fila[2]));

        var tabla = cuerpo.ChildElements.ToList().FindIndex(e => e is Table);
        var detalle = cuerpo.ChildElements.ToList().FindIndex(e => e.InnerText == "Detalle");
        Assert.True(tabla < detalle);
    }

    [Fact]
    public async Task El_detalle_trae_cada_hallazgo_con_sus_datos_y_en_el_mismo_orden()
    {
        var parrafos = Parrafos(await Descargar());

        var hallazgos = (await Leer($"{P101}/hallazgos")).EnumerateArray().ToList();
        Assert.Equal(
            hallazgos.Select(h => $"{h.GetProperty("numero").GetString()} · {h.GetProperty("frase").GetString()}"),
            parrafos.Where(texto => texto.StartsWith("H-")));
        Assert.All(hallazgos, h =>
        {
            Assert.Contains($"Dónde: {h.GetProperty("donde").GetString()}", parrafos);
            Assert.Contains($"Qué se ve: {h.GetProperty("queSeVe").GetString()}", parrafos);
            Assert.Contains($"Pregunta para el equipo: {h.GetProperty("pregunta").GetString()}", parrafos);
        });
        Assert.Equal(3, parrafos.Count(texto => texto == "Tipo: Duda técnica"));
        Assert.Contains("Requisito: R-08", parrafos);
    }

    [Fact]
    public async Task Un_hallazgo_decidido_lleva_su_decision_en_el_resumen_y_en_el_detalle()
    {
        var id = (await Leer($"{P101}/hallazgos"))[7].GetProperty("id").GetInt32();
        await cliente.PutAsJsonAsync($"/api/hallazgos/{id}/decision", new { decision = "Se acepta", persona = "Compras" });

        var cuerpo = await Descargar();

        var resumen = Resumen(cuerpo);
        Assert.Equal("Sin decidir", resumen[1][3]);
        Assert.Equal("Se acepta · Compras · 11/12/2026", resumen[8][3]);
        Assert.Contains("Decisión: Se acepta · Compras · 11/12/2026", Parrafos(cuerpo));
    }

    [Fact]
    public async Task RN_07_lleva_la_fecha_en_que_se_creo()
    {
        Assert.Equal("Creada el 11/12/2026 a las 10:00", Parrafos(await Descargar())[1]);

        fabrica.Reloj.Advance(TimeSpan.FromDays(1));

        Assert.Equal("Creada el 12/12/2026 a las 10:00", Parrafos(await Descargar())[1]);
    }

    [Fact]
    public async Task Una_revision_sin_hallazgos_tambien_se_descarga()
    {
        await ConDatos(async datos =>
        {
            datos.Proyectos.Add(new Proyecto { Codigo = "P-102", Nombre = "Otro producto", Fase = "Diseño" });
            await datos.SaveChangesAsync();
        });

        var cuerpo = await Descargar("P-102");

        Assert.Empty(cuerpo.Elements<Table>());
        Assert.Contains("Esta revisión no tiene ningún hallazgo.", Parrafos(cuerpo));
    }
}
