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
    }
}
