using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public record RequisitoEnLista(
    string Numero, string Texto, string Origen, string Ensayo, Cobertura Cobertura, Resultado? Resultado);

public record ListaDeRequisitos(Recuento Recuento, IEnumerable<string> Origenes, IEnumerable<RequisitoEnLista> Requisitos);

public record EnsayoEnFicha(int Id, string Metodo, Resultado Resultado, DateOnly? Fecha, string Evidencia);

public record FichaDeRequisito(
    string Numero, string Texto, string Origen, string Seccion, string Componentes, Cobertura Cobertura, string QueFalta,
    Resultado? Resultado, IEnumerable<EnsayoEnFicha> Ensayos, IEnumerable<HallazgoEnLista> HallazgosAbiertos);

public record CambioDeCobertura(Cobertura Cobertura, string? QueFalta);

public record EnsayoNuevo(string? Metodo);

public record ResultadoDeEnsayo(Resultado Resultado, DateOnly? Fecha, string? Evidencia);

public static class RequisitosRutas
{
    public static void MapearRequisitos(this IEndpointRouteBuilder rutas)
    {
        var grupo = rutas.MapGroup("/api/proyectos/{codigo}/requisitos").WithTags("Requisitos");

        grupo.MapGet("", async (string codigo, Cobertura? cobertura, string? origen, BaseDeDatos datos) =>
            await Lista(datos, codigo, cobertura, origen) is { } lista ? Results.Ok(lista) : Results.NotFound())
            .WithSummary("Los requisitos, filtrados por cobertura y por origen")
            .Produces<ListaDeRequisitos>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapGet("{numero}", async (string codigo, string numero, BaseDeDatos datos) =>
            await Buscar(datos, codigo, numero) is { } requisito
                ? Results.Ok(await Ficha(datos, requisito))
                : Results.NotFound())
            .WithSummary("La ficha de un requisito")
            .Produces<FichaDeRequisito>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPut("{numero}", async (string codigo, string numero, CambioDeCobertura cambio, BaseDeDatos datos) =>
        {
            if (await Buscar(datos, codigo, numero) is not { } requisito) return Results.NotFound();
            requisito.CambiarCobertura(cambio.Cobertura, cambio.QueFalta);
            await datos.SaveChangesAsync();
            return Results.Ok(await Ficha(datos, requisito));
        })
            .WithSummary("Cambiar la cobertura de un requisito")
            .Produces<FichaDeRequisito>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        grupo.MapPost("{numero}/ensayos", async (string codigo, string numero, EnsayoNuevo nuevo, BaseDeDatos datos) =>
        {
            if (await Buscar(datos, codigo, numero) is not { } requisito) return Results.NotFound();
            requisito.AñadirEnsayo(nuevo.Metodo);
            await datos.SaveChangesAsync();
            return Results.Ok(await Ficha(datos, requisito));
        })
            .WithSummary("Añadir un ensayo a un requisito")
            .Produces<FichaDeRequisito>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        // Devuelve la ficha entera: al anotar un ensayo cambia también el resultado del requisito.
        rutas.MapPut("/api/ensayos/{id:int}", async (int id, ResultadoDeEnsayo anotado, BaseDeDatos datos) =>
        {
            var requisito = await datos.Requisitos.Include(r => r.Ensayos)
                .SingleOrDefaultAsync(r => r.Ensayos.Any(e => e.Id == id));
            if (requisito is null) return Results.NotFound();
            requisito.Ensayos.Single(e => e.Id == id).Anotar(anotado.Resultado, anotado.Fecha, anotado.Evidencia);
            await datos.SaveChangesAsync();
            return Results.Ok(await Ficha(datos, requisito));
        })
            .WithTags("Requisitos")
            .WithSummary("Anotar el resultado de un ensayo")
            .Produces<FichaDeRequisito>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    public static async Task<ListaDeRequisitos?> Lista(BaseDeDatos datos, string codigo, Cobertura? cobertura, string? origen)
    {
        var proyecto = await datos.Proyectos.AsNoTracking()
            .Include(p => p.Requisitos).ThenInclude(r => r.Ensayos)
            .SingleOrDefaultAsync(p => p.Codigo == codigo);
        if (proyecto is null) return null;

        var requisitos = proyecto.Requisitos
            .Where(r => cobertura is null || r.Cobertura == cobertura)
            .Where(r => string.IsNullOrEmpty(origen) || r.Origen == origen)
            .OrderBy(r => r.Numero)
            .Select(r => new RequisitoEnLista(
                r.Numero, r.Texto, r.Origen, string.Join(" · ", r.Ensayos.Select(e => e.Metodo).Distinct()), r.Cobertura, r.Resultado));

        // El recuento y los orígenes son de todo el proyecto, también con un filtro puesto.
        var origenes = proyecto.Requisitos.Select(r => r.Origen).Distinct().Order();
        return new ListaDeRequisitos(Recuento.De(proyecto.Requisitos), origenes, requisitos);
    }

    public static Task<Requisito?> Buscar(BaseDeDatos datos, string codigo, string numero) =>
        datos.Requisitos.Include(r => r.Ensayos)
            .SingleOrDefaultAsync(r => r.Numero == numero
                && datos.Proyectos.Any(p => p.Id == r.ProyectoId && p.Codigo == codigo));

    public static async Task<FichaDeRequisito> Ficha(BaseDeDatos datos, Requisito r)
    {
        var hallazgos = await datos.Hallazgos.AsNoTracking()
            .Where(h => h.ProyectoId == r.ProyectoId && h.Requisito == r.Numero && h.Decision == null)
            .ToListAsync();

        return new(
            r.Numero, r.Texto, r.Origen, r.Seccion, r.Componentes, r.Cobertura, r.QueFalta, r.Resultado,
            r.Ensayos.Select(e => new EnsayoEnFicha(e.Id, e.Metodo, e.Resultado, e.Fecha, e.Evidencia)),
            hallazgos.EnOrden().Select(HallazgoEnLista.De));
    }
}
