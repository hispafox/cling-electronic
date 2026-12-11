using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public record HallazgoEnLista(
    int Id, string Numero, string Frase, TipoDeHallazgo Tipo, Gravedad Gravedad, string Donde, string QueSeVe, string Pregunta,
    string? Requisito, string? Decision, string? DecididoPor, DateTimeOffset? DecididoEl)
{
    public static HallazgoEnLista De(Hallazgo h) => new(
        h.Id, h.Numero, h.Frase, h.Tipo, h.Gravedad, h.Donde, h.QueSeVe, h.Pregunta,
        h.Requisito, h.Decision, h.DecididoPor, h.DecididoEl);
}

public record HallazgoNuevo(
    string? Frase, TipoDeHallazgo? Tipo, Gravedad? Gravedad, string? Donde, string? QueSeVe, string? Pregunta, string? Requisito);

public record DecisionNueva(string? Decision, string? Persona);

public static class HallazgosRutas
{
    /// <summary>De mayor a menor gravedad y, dentro de cada una, por número.</summary>
    public static IEnumerable<Hallazgo> EnOrden(this IEnumerable<Hallazgo> hallazgos) =>
        hallazgos.OrderBy(h => h.Gravedad).ThenBy(h => h.Numero);

    public static void MapearHallazgos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/api/proyectos/{codigo}/hallazgos", async (string codigo, BaseDeDatos datos) =>
            await datos.Proyectos.AsNoTracking().Include(p => p.Hallazgos).SingleOrDefaultAsync(p => p.Codigo == codigo) is { } proyecto
                ? Results.Ok(proyecto.Hallazgos.EnOrden().Select(HallazgoEnLista.De))
                : Results.NotFound())
            .WithTags("Hallazgos")
            .WithSummary("Los hallazgos, de mayor a menor gravedad")
            .Produces<IEnumerable<HallazgoEnLista>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        rutas.MapPost("/api/proyectos/{codigo}/hallazgos", async (string codigo, HallazgoNuevo nuevo, BaseDeDatos datos) =>
        {
            var proyecto = await datos.Proyectos.Include(p => p.Requisitos).Include(p => p.Hallazgos)
                .SingleOrDefaultAsync(p => p.Codigo == codigo);
            if (proyecto is null) return Results.NotFound();

            var hallazgo = proyecto.ApuntarHallazgo(nuevo);
            await datos.SaveChangesAsync();
            return Results.Ok(HallazgoEnLista.De(hallazgo));
        })
            .WithTags("Hallazgos")
            .WithSummary("Apuntar un hallazgo")
            .Produces<HallazgoEnLista>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        rutas.MapPut("/api/hallazgos/{id:int}/decision", async (int id, DecisionNueva nueva, BaseDeDatos datos, TimeProvider reloj) =>
        {
            if (await datos.Hallazgos.FindAsync(id) is not { } hallazgo) return Results.NotFound();

            hallazgo.Decidir(nueva.Decision, nueva.Persona, reloj.GetLocalNow());
            await datos.SaveChangesAsync();
            return Results.Ok(HallazgoEnLista.De(hallazgo));
        })
            .WithTags("Hallazgos")
            .WithSummary("Decidir un hallazgo: qué se hace, quién lo decide y cuándo")
            .Produces<HallazgoEnLista>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
