using CsvHelper;

namespace Cuaderno;

/// <summary>Lee la matriz en CSV. RN-06: si una línea está mal, no se importa ninguna.</summary>
public static class ImportarMatriz
{
    private const string Numero = "Requisito";
    private const string Texto = "Qué tiene que cumplir";
    private const string Origen = "De dónde sale";
    private const string Seccion = "Sección del diseño";
    private const string Componentes = "Componentes";
    private const string Ensayo = "Ensayo previsto (sección 10)";
    private const string Estado = "Estado";
    private const string QueFalta = "Qué falta";

    private static readonly string[] Columnas = [Numero, Texto, Origen, Seccion, Componentes, Ensayo, Estado, QueFalta];

    private static readonly CsvReaderOptions Opciones = new()
    {
        Separator = ';',
        TrimWhitespace = true,
        TrackLineNumbers = true,
        MalformedData = CsvMalformedDataHandling.Throw,
    };

    public static List<Requisito> Leer(string texto, IEnumerable<string> numerosQueYaEstan)
    {
        if (string.IsNullOrWhiteSpace(texto)) throw new ReglaIncumplida("El fichero está vacío.");

        var requisitos = new List<Requisito>();
        var errores = new List<string>();
        var usados = numerosQueYaEstan.ToHashSet(StringComparer.OrdinalIgnoreCase);

        using var csv = CsvReader.FromText(texto, Opciones);
        try
        {
            var faltan = Columnas.Where(columna => !csv.TryGetFieldIndex(columna, out _)).ToList();
            if (faltan.Count > 0)
                throw new ReglaIncumplida($"Línea 1: faltan las columnas {string.Join(", ", faltan)}. Si están, guarda el fichero como «CSV UTF-8».");

            while (csv.Read())
            {
                try
                {
                    requisitos.Add(LeerLinea(csv, usados));
                }
                catch (ReglaIncumplida error)
                {
                    errores.Add($"Línea {csv.LineNumber}: {error.Message}");
                }
            }
        }
        catch (CsvFormatException error)
        {
            errores.Add($"Línea {error.LineNumber}: las comillas no están bien puestas.");
        }

        if (errores.Count > 0)
            throw new ReglaIncumplida("No se ha importado ningún requisito.\n" + string.Join("\n", errores));
        if (requisitos.Count == 0)
            throw new ReglaIncumplida("El fichero solo tiene la cabecera.");

        return requisitos;
    }

    private static Requisito LeerLinea(CsvReader csv, HashSet<string> usados)
    {
        if (csv.FieldCount > csv.Headers.Count)
            throw new ReglaIncumplida("sobran columnas. Si un texto lleva punto y coma, ponlo entre comillas.");

        var numero = csv.GetString(Numero);
        if (numero == "") throw new ReglaIncumplida("falta el número del requisito.");
        if (!usados.Add(numero)) throw new ReglaIncumplida($"el número {numero} está repetido.");
        if (csv.GetString(Texto) == "") throw new ReglaIncumplida($"{numero} no dice qué tiene que cumplir.");

        var cobertura = csv.GetString(Estado) switch
        {
            "Con ensayo" => Cobertura.ConEnsayo,
            "Parcial" => Cobertura.Parcial,
            "Sin ensayo" => Cobertura.SinEnsayo,
            var otro => throw new ReglaIncumplida($"{numero} tiene un estado que no existe: «{otro}»."),
        };

        var requisito = new Requisito
        {
            Numero = numero,
            Texto = csv.GetString(Texto),
            Origen = csv.GetString(Origen),
            Seccion = csv.GetString(Seccion),
            Componentes = csv.GetString(Componentes),
        };
        if (csv.GetString(Ensayo) != "") requisito.AñadirEnsayo(csv.GetString(Ensayo));
        requisito.CambiarCobertura(cobertura, csv.GetString(QueFalta));
        return requisito;
    }
}
