using System.Net.Http.Json;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;

namespace Cuaderno.Pruebas;

/// <summary>Cada prueba descarga el Excel, lo vuelve a abrir y lo compara con los datos.</summary>
public class MatrizEnExcelPruebas : PruebaDeApi
{
    private async Task<IXLWorksheet> Descargar()
    {
        var respuesta = await cliente.GetAsync($"{P101}/matriz.xlsx");
        Assert.Equal("P-101-matriz.xlsx", respuesta.Content.Headers.ContentDisposition?.FileName);
        return new XLWorkbook(await respuesta.Content.ReadAsStreamAsync()).Worksheet("Trazabilidad");
    }

    private static string[] Fila(IXLWorksheet hoja, int fila) =>
        [.. Enumerable.Range(1, 9).Select(columna => hoja.Cell(fila, columna).GetString())];

    private static int[] Recuento(IXLWorksheet hoja) =>
        [.. Enumerable.Range(3, 4).Select(fila => hoja.Cell(fila, 2).GetValue<int>())];

    [Fact]
    public async Task Lleva_las_columnas_y_las_filas_de_la_matriz_importada()
    {
        await Importar(Matriz);

        var hoja = await Descargar();

        var lineas = Matriz.Trim().Split('\n', StringSplitOptions.TrimEntries).Select(linea => linea.Split(';')).ToList();
        Assert.Equal(16, lineas.Count);
        Assert.Equal(lineas, Enumerable.Range(8, 16).Select(fila => Fila(hoja, fila)));
        Assert.Equal(23, hoja.LastRowUsed()!.RowNumber());
    }

    [Fact]
    public async Task El_recuento_va_con_formulas_y_coincide_con_el_de_la_pantalla()
    {
        await Importar(Matriz);
        await cliente.PostAsJsonAsync($"{P101}/requisitos/R-05/ensayos", new { metodo = "Mirar la luz al acabar un ciclo" });
        await cliente.PutAsJsonAsync($"{P101}/requisitos/R-05", new { cobertura = "ConEnsayo", queFalta = "" });

        var hoja = await Descargar();

        var lista = await Leer($"{P101}/requisitos");
        Assert.Equal([15, 9, 3, 3], Recuento(hoja));
        Assert.Equal(Cifras(lista.GetProperty("recuento")), Recuento(hoja));
        Assert.Equal("COUNTA(A9:A23)", hoja.Cell("B3").FormulaA1);
        Assert.Equal("COUNTIF(G9:G23,A6)", hoja.Cell("B6").FormulaA1);
    }

    [Fact]
    public async Task Los_ensayos_y_su_evidencia_salen_en_su_fila()
    {
        await Importar(Matriz);
        var ensayo = (await Leer($"{P101}/requisitos/R-08")).GetProperty("ensayos")[0].GetProperty("id").GetInt32();
        await cliente.PutAsJsonAsync($"/api/ensayos/{ensayo}", new { resultado = "Cumple", fecha = "2026-12-11", evidencia = "Acta 12" });
        await cliente.PostAsJsonAsync($"{P101}/requisitos/R-08/ensayos", new { metodo = "Nivel 7 con pan grande" });

        var fila = Fila(await Descargar(), 16);

        Assert.Equal("R-08", fila[0]);
        Assert.Equal("Funcionamiento anormal (fallo del temporizador)\nNivel 7 con pan grande", fila[5]);
        Assert.Equal("Acta 12", fila[8]);
    }

    [Fact]
    public async Task RN_07_lleva_la_fecha_en_que_se_creo()
    {
        Assert.Equal("Creada el 11/12/2026 a las 10:00", (await Descargar()).Cell("A2").GetString());

        fabrica.Reloj.Advance(TimeSpan.FromDays(1));

        Assert.Equal("Creada el 12/12/2026 a las 10:00", (await Descargar()).Cell("A2").GetString());
    }

    [Fact]
    public async Task Cada_cobertura_tiene_su_color()
    {
        await Importar(Matriz);
        var hoja = await Descargar();

        string Color(string celda) => hoja.Cell(celda).Style.Fill.BackgroundColor.Color.ToArgb().ToString("X8")[2..];

        Assert.Equal(["DDEFD9", "FFF2CC", "F8CBAD"], [Color("G9"), Color("G10"), Color("G13")]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task El_fichero_cumple_el_formato_de_Excel_tambien_sin_requisitos(bool conRequisitos)
    {
        if (conRequisitos) await Importar(Matriz);

        using var documento = SpreadsheetDocument.Open(new MemoryStream(await cliente.GetByteArrayAsync($"{P101}/matriz.xlsx")), false);

        Assert.Empty(new OpenXmlValidator().Validate(documento).Select(error => $"{error.Path?.XPath}: {error.Description}"));
    }

    [Fact]
    public async Task Sin_requisitos_el_recuento_es_cero() =>
        Assert.Equal(new int[4], Recuento(await Descargar()));
}
