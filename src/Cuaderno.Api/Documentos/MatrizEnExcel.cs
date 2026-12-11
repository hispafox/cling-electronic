using ClosedXML.Excel;

namespace Cuaderno;

/// <summary>La matriz de siempre, en Excel. RN-07: sale de los mismos datos que la pantalla y dice cuándo se creó.</summary>
public static class MatrizEnExcel
{
    private const int Cabecera = 8;

    private static readonly (string Titulo, int Ancho, Func<Requisito, string> Valor)[] Columnas =
    [
        ("Requisito", 12, r => r.Numero),
        ("Qué tiene que cumplir", 44, r => r.Texto),
        ("De dónde sale", 20, r => r.Origen),
        ("Sección del diseño", 14, r => r.Seccion),
        ("Componentes", 20, r => r.Componentes),
        ("Ensayo previsto (sección 10)", 40, r => string.Join("\n", r.Ensayos.Select(e => e.Metodo).Distinct())),
        ("Estado", 13, r => r.Cobertura.Texto()),
        ("Qué falta", 40, r => r.QueFalta),
        ("Evidencia", 24, Evidencia),
    ];

    public static byte[] Crear(Proyecto proyecto, DateTimeOffset creada)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.AddWorksheet("Trazabilidad");
        hoja.Cell("A1").SetValue($"Trazabilidad de {proyecto.Codigo} · {proyecto.Nombre}").Style.Font.SetBold().Font.SetFontSize(14);
        hoja.Cell("A2").SetValue($"Creada el {creada.ConHora()}");

        for (var c = 0; c < Columnas.Length; c++)
        {
            hoja.Column(c + 1).Width = Columnas[c].Ancho;
            hoja.Cell(Cabecera, c + 1).SetValue(Columnas[c].Titulo).Style
                .Font.SetBold().Font.SetFontColor(XLColor.White).Fill.SetBackgroundColor(XLColor.FromHtml("#1F3A5F"));
        }

        var fila = Cabecera;
        foreach (var requisito in proyecto.Requisitos.OrderBy(r => r.Numero))
        {
            fila++;
            for (var c = 0; c < Columnas.Length; c++)
                hoja.Cell(fila, c + 1).SetValue(Columnas[c].Valor(requisito)).Style
                    .Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Top);
            hoja.Cell(fila, 7).Style.Fill.SetBackgroundColor(Color(requisito.Cobertura));
        }

        // El recuento va con fórmulas: si alguien corrige un estado en el Excel, la cuenta sigue bien.
        var (primera, ultima) = (Cabecera + 1, Math.Max(fila, Cabecera + 1));
        Contar(3, "Requisitos", $"COUNTA(A{primera}:A{ultima})");
        Contar(4, Cobertura.ConEnsayo.Texto(), $"COUNTIF(G{primera}:G{ultima},A4)");
        Contar(5, Cobertura.Parcial.Texto(), $"COUNTIF(G{primera}:G{ultima},A5)");
        Contar(6, Cobertura.SinEnsayo.Texto(), $"COUNTIF(G{primera}:G{ultima},A6)");

        hoja.SheetView.Freeze(Cabecera, 1);
        hoja.Range(Cabecera, 1, ultima, Columnas.Length).SetAutoFilter();

        using var memoria = new MemoryStream();
        // Con las fórmulas ya calculadas, el recuento se ve también en la vista protegida.
        libro.SaveAs(memoria, new SaveOptions { EvaluateFormulasBeforeSaving = true });
        return memoria.ToArray();

        void Contar(int fila, string texto, string formula)
        {
            hoja.Cell(fila, 1).SetValue(texto).Style.Font.SetBold();
            hoja.Cell(fila, 2).SetFormulaA1(formula).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        }
    }

    private static string Evidencia(Requisito requisito)
    {
        var escritas = requisito.Ensayos.Select(e => e.Evidencia).Where(evidencia => evidencia != "").ToList();
        return escritas.Count == 0 ? "Pendiente" : string.Join("\n", escritas);
    }

    private static XLColor Color(Cobertura cobertura) => XLColor.FromHtml(cobertura switch
    {
        Cobertura.ConEnsayo => "#DDEFD9",
        Cobertura.Parcial => "#FFF2CC",
        _ => "#F8CBAD",
    });
}
