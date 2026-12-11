using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

/// <summary>Los cuarenta productos de datos/cartera. Pasan por las mismas reglas que lo que se escribe en la pantalla.</summary>
public static class CargaDeCartera
{
    public static async Task Aplicar(BaseDeDatos datos, string carpeta)
    {
        var productos = Filas(carpeta, "productos");
        var primero = productos[0]["Producto"];
        if (await datos.Proyectos.AnyAsync(p => p.Codigo == primero)) return;

        var requisitos = Filas(carpeta, "requisitos").ToLookup(f => f["Producto"]);
        var ensayos = Filas(carpeta, "ensayos").ToLookup(f => (f["Producto"], f["Requisito"]));
        var hallazgos = Filas(carpeta, "hallazgos").ToLookup(f => f["Producto"]);

        foreach (var fila in productos)
        {
            var proyecto = new Proyecto { Codigo = fila["Producto"], Nombre = fila["Nombre"], Fase = fila["Fase"] };
            proyecto.Requisitos.AddRange(requisitos[proyecto.Codigo].Select(r => LeerRequisito(r, ensayos[(proyecto.Codigo, r["Requisito"])])));
            proyecto.Hallazgos.AddRange(hallazgos[proyecto.Codigo].Select(LeerHallazgo));
            datos.Proyectos.Add(proyecto);
        }

        await datos.SaveChangesAsync();
    }

    private static Requisito LeerRequisito(Dictionary<string, string> fila, IEnumerable<Dictionary<string, string>> ensayos)
    {
        var requisito = new Requisito
        {
            Numero = fila["Requisito"],
            Texto = fila["Qué tiene que cumplir"],
            Origen = fila["Origen"],
            Seccion = fila["Sección"],
            Componentes = fila["Componentes"],
        };

        foreach (var ensayo in ensayos)
        {
            requisito.AñadirEnsayo(ensayo["Método"]);
            if (ensayo["Fecha"] != "")
                requisito.Ensayos[^1].Anotar(
                    ensayo["Resultado"] == "Cumple" ? Resultado.Cumple : Resultado.NoCumple,
                    Fecha(ensayo["Fecha"]),
                    $"{ensayo["Muestra"]}: {ensayo["Medida"]} {ensayo["Unidad"]} · {ensayo["Evidencia"]}");
        }

        requisito.CambiarCobertura(
            fila["Cobertura"] switch { "Con ensayo" => Cobertura.ConEnsayo, "Parcial" => Cobertura.Parcial, _ => Cobertura.SinEnsayo },
            fila["Qué falta"]);
        return requisito;
    }

    private static Hallazgo LeerHallazgo(Dictionary<string, string> fila)
    {
        var hallazgo = new Hallazgo
        {
            Numero = fila["Hallazgo"],
            Frase = fila["Frase"],
            Tipo = fila["Tipo"] switch { "Contradicción" => TipoDeHallazgo.Contradiccion, "Hueco" => TipoDeHallazgo.Hueco, _ => TipoDeHallazgo.DudaTecnica },
            Gravedad = fila["Gravedad"] switch { "Bloquea" => Gravedad.Bloquea, "Corregir" => Gravedad.Corregir, _ => Gravedad.Observacion },
            Donde = fila["Dónde"],
            QueSeVe = fila["Qué se ve"],
            Pregunta = fila["Pregunta"],
            Requisito = fila["Requisito"],
        };
        if (fila["Decisión"] != "")
            hallazgo.Decidir(fila["Decisión"], fila["Decide"], new DateTimeOffset(Fecha(fila["Cerrado"]), new TimeOnly(12, 0), TimeSpan.Zero));
        return hallazgo;
    }

    private static DateOnly Fecha(string texto) => DateOnly.ParseExact(texto, "dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static List<Dictionary<string, string>> Filas(string carpeta, string nombre)
    {
        using var csv = CsvReader.FromText(File.ReadAllText(Path.Combine(carpeta, $"{nombre}.csv")), new CsvReaderOptions { Separator = ';' });
        var filas = new List<Dictionary<string, string>>();
        while (csv.Read())
            filas.Add(csv.Headers.ToDictionary(columna => columna, columna => csv.GetString(columna)));
        return filas;
    }
}
