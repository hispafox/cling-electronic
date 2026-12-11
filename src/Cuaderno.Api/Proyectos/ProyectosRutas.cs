using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public record Recuento(int Total, int ConEnsayo, int Parcial, int SinEnsayo)
{
    public static Recuento De(IReadOnlyCollection<Requisito> requisitos) => new(
        requisitos.Count,
        requisitos.Count(r => r.Cobertura == Cobertura.ConEnsayo),
        requisitos.Count(r => r.Cobertura == Cobertura.Parcial),
        requisitos.Count(r => r.Cobertura == Cobertura.SinEnsayo));
}

/// <param name="NoCumplen">Requisitos con algún ensayo que no cumple.</param>
/// <param name="Bloquean">Hallazgos que bloquean y siguen sin decidir.</param>
public record ProyectoEnLista(string Codigo, string Nombre, string Fase, Recuento Recuento, int NoCumplen, int Bloquean);

public static class ProyectosRutas
{
    /// <summary>Las cuentas las hace la base de datos: con cuarenta productos no hace falta traer miles de filas.</summary>
    public static Task<List<ProyectoEnLista>> Lista(BaseDeDatos datos) =>
        datos.Proyectos.OrderBy(p => p.Codigo).Select(p => new ProyectoEnLista(
            p.Codigo, p.Nombre, p.Fase,
            new Recuento(
                p.Requisitos.Count,
                p.Requisitos.Count(r => r.Cobertura == Cobertura.ConEnsayo),
                p.Requisitos.Count(r => r.Cobertura == Cobertura.Parcial),
                p.Requisitos.Count(r => r.Cobertura == Cobertura.SinEnsayo)),
            p.Requisitos.Count(r => r.Ensayos.Any(e => e.Resultado == Resultado.NoCumple)),
            p.Hallazgos.Count(h => h.Gravedad == Gravedad.Bloquea && h.Decision == null))).ToListAsync();

    public static void MapearProyectos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/api/proyectos", (BaseDeDatos datos) => Lista(datos))
            .WithTags("Proyectos")
            .WithSummary("Los productos, con su recuento, lo que no cumple y lo que los bloquea");

        rutas.MapPost("/api/proyectos/{codigo}/importar", async (string codigo, HttpRequest peticion, BaseDeDatos datos) =>
        {
            var proyecto = await datos.Proyectos.Include(p => p.Requisitos).SingleOrDefaultAsync(p => p.Codigo == codigo);
            if (proyecto is null) return Results.NotFound();

            using var lector = new StreamReader(peticion.Body);
            var texto = await lector.ReadToEndAsync();
            proyecto.Requisitos.AddRange(ImportarMatriz.Leer(texto, proyecto.Requisitos.Select(r => r.Numero)));
            await datos.SaveChangesAsync();
            return Results.Ok(Recuento.De(proyecto.Requisitos));
        })
            .WithTags("Proyectos")
            .WithSummary("Importar la matriz en CSV: entran todas las líneas o ninguna")
            .Accepts<string>("text/csv")
            .Produces<Recuento>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
