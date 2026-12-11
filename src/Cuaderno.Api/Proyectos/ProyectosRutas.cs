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

public record ProyectoEnLista(string Codigo, string Nombre, string Fase, Recuento Recuento);

public static class ProyectosRutas
{
    public static void MapearProyectos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/api/proyectos", async (BaseDeDatos datos) =>
            (await datos.Proyectos.AsNoTracking().Include(p => p.Requisitos).OrderBy(p => p.Codigo).ToListAsync())
            .Select(p => new ProyectoEnLista(p.Codigo, p.Nombre, p.Fase, Recuento.De(p.Requisitos))))
            .WithTags("Proyectos")
            .WithSummary("Los productos, con su recuento");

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
