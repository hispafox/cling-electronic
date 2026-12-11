using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public static class DocumentosRutas
{
    private const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public static void MapearDocumentos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/api/proyectos/{codigo}/matriz.xlsx", async (string codigo, BaseDeDatos datos, TimeProvider reloj) =>
            await datos.Proyectos.AsNoTracking()
                .Include(p => p.Requisitos).ThenInclude(r => r.Ensayos)
                .SingleOrDefaultAsync(p => p.Codigo == codigo) is { } proyecto
                ? Results.File(MatrizEnExcel.Crear(proyecto, reloj.GetLocalNow()), Excel, $"{codigo}-matriz.xlsx")
                : Results.NotFound());
    }
}
