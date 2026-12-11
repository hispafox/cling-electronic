using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Cuaderno;

/// <summary>La revisión en Word: resumen y detalle. RN-07: sale de los mismos datos que la pantalla y dice cuándo se creó.</summary>
public static class RevisionEnWord
{
    /// <summary>Los anchos de las columnas del resumen, en vigésimas de punto. Suman el ancho de un A4 sin sus márgenes.</summary>
    private static readonly int[] Anchos = [900, 4638, 1500, 2600];

    public static byte[] Crear(Proyecto proyecto, DateTimeOffset creada)
    {
        var hallazgos = proyecto.Hallazgos.EnOrden().ToList();
        var cuerpo = new Body(
            Parrafo($"Revisión de {proyecto.Codigo} · {proyecto.Nombre}", "Titulo"),
            Parrafo($"Creada el {creada.ConHora()}"),
            Parrafo("Resumen", "Apartado"));

        if (hallazgos.Count == 0)
        {
            cuerpo.Append(Parrafo("Esta revisión no tiene ningún hallazgo."));
        }
        else
        {
            cuerpo.Append(Resumen(hallazgos), Parrafo("Detalle", "Apartado"));
            foreach (var hallazgo in hallazgos) cuerpo.Append(Detalle(hallazgo));
        }

        cuerpo.Append(new SectionProperties(
            new PageSize { Width = 11906, Height = 16838 },
            new PageMargin { Top = 1134, Right = 1134, Bottom = 1134, Left = 1134, Header = 709, Footer = 709, Gutter = 0 }));

        using var memoria = new MemoryStream();
        using (var word = WordprocessingDocument.Create(memoria, WordprocessingDocumentType.Document))
        {
            var principal = word.AddMainDocumentPart();
            principal.Document = new Document(cuerpo);
            principal.AddNewPart<StyleDefinitionsPart>().Styles = Estilos();
        }
        return memoria.ToArray();
    }

    private static Table Resumen(List<Hallazgo> hallazgos)
    {
        var tabla = new Table(
            new TableProperties(
                new TableWidth { Width = $"{Anchos.Sum()}", Type = TableWidthUnitValues.Dxa },
                new TableBorders(
                    Linea<TopBorder>(), Linea<LeftBorder>(), Linea<BottomBorder>(), Linea<RightBorder>(),
                    Linea<InsideHorizontalBorder>(), Linea<InsideVerticalBorder>())),
            new TableGrid(Anchos.Select(ancho => new GridColumn { Width = $"{ancho}" })));

        var cabecera = Fila("D5DDE1", "N.º", "Hallazgo", "Gravedad", "Decisión");
        cabecera.PrependChild(new TableRowProperties(new TableHeader())); // Se repite si la tabla pasa de página.
        tabla.Append(cabecera);

        foreach (var h in hallazgos)
        {
            var fila = Fila(null, h.Numero, h.Frase, h.Gravedad.Texto(), Decision(h));
            Pintar(fila.Elements<TableCell>().ElementAt(2), Color(h.Gravedad));
            tabla.Append(fila);
        }
        return tabla;
    }

    private static IEnumerable<Paragraph> Detalle(Hallazgo h)
    {
        yield return Parrafo($"{h.Numero} · {h.Frase}", "Hallazgo");
        yield return Dato("Tipo", h.Tipo.Texto());
        yield return Dato("Gravedad", h.Gravedad.Texto());
        yield return Dato("Dónde", h.Donde);
        if (h.Requisito is not null) yield return Dato("Requisito", h.Requisito);
        yield return Dato("Qué se ve", h.QueSeVe);
        yield return Dato("Pregunta para el equipo", h.Pregunta);
        yield return Dato("Decisión", Decision(h));
    }

    private static string Decision(Hallazgo h) =>
        h.Decision is null ? "Sin decidir" : $"{h.Decision} · {h.DecididoPor} · {h.DecididoEl!.Value.Dia()}";

    private static Paragraph Parrafo(string texto, string? estilo = null)
    {
        var parrafo = new Paragraph(new Run(new Text(texto)));
        if (estilo is not null) parrafo.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = estilo }));
        return parrafo;
    }

    private static Paragraph Dato(string nombre, string valor) => new(
        new Run(new RunProperties(new Bold()), new Text($"{nombre}: ") { Space = SpaceProcessingModeValues.Preserve }),
        new Run(new Text(valor)));

    private static TableRow Fila(string? color, params string[] textos) => new(textos.Select((texto, columna) =>
    {
        var celda = new TableCell(
            new TableCellProperties(new TableCellWidth { Width = $"{Anchos[columna]}", Type = TableWidthUnitValues.Dxa }),
            Parrafo(texto));
        if (color is not null) Pintar(celda, color);
        return celda;
    }));

    private static void Pintar(TableCell celda, string color) =>
        celda.TableCellProperties!.Append(new Shading { Val = ShadingPatternValues.Clear, Fill = color });

    private static string Color(Gravedad gravedad) => gravedad switch
    {
        Gravedad.Bloquea => "F8CBAD",
        Gravedad.Corregir => "FFF2CC",
        _ => "DDEBF7",
    };

    private static T Linea<T>() where T : BorderType, new() => new() { Val = BorderValues.Single, Size = 4, Color = "8A9AA3" };

    private static Styles Estilos() => new(
        new DocDefaults(
            new RunPropertiesDefault(new RunPropertiesBaseStyle(
                new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri" },
                new FontSize { Val = "22" },
                new Languages { Val = "es-ES" })),
            new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(new SpacingBetweenLines { After = "80" }))),
        new Style(new StyleName { Val = "Normal" }) { Type = StyleValues.Paragraph, StyleId = "Normal", Default = true },
        Estilo("Titulo", "Title", "36", nivel: null),
        Estilo("Apartado", "heading 1", "28", nivel: 0),
        Estilo("Hallazgo", "heading 2", "24", nivel: 1));

    /// <summary>Con los nombres «heading» de Word, los títulos salen en el panel de navegación.</summary>
    private static Style Estilo(string id, string nombre, string tamaño, int? nivel)
    {
        var parrafo = new StyleParagraphProperties(new KeepNext(), new SpacingBetweenLines { Before = "240", After = "80" });
        if (nivel is not null) parrafo.Append(new OutlineLevel { Val = nivel });

        return new Style(
            new StyleName { Val = nombre },
            new BasedOn { Val = "Normal" },
            parrafo,
            new StyleRunProperties(new Bold(), new Color { Val = "1F3A5F" }, new FontSize { Val = tamaño }))
        { Type = StyleValues.Paragraph, StyleId = id };
    }
}
