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
            .Select(p => new ProyectoEnLista(p.Codigo, p.Nombre, p.Fase, Recuento.De(p.Requisitos))));
    }
}
