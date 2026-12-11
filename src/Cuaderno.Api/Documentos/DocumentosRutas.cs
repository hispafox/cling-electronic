using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

public static class DocumentosRutas
{
    private const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string Word = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    public static void MapearDocumentos(this IEndpointRouteBuilder rutas)
    {
        rutas.MapGet("/api/proyectos/{codigo}/matriz.xlsx", async (string codigo, BaseDeDatos datos, TimeProvider reloj) =>
            await datos.Proyectos.AsNoTracking()
                .Include(p => p.Requisitos).ThenInclude(r => r.Ensayos)
                .SingleOrDefaultAsync(p => p.Codigo == codigo) is { } proyecto
                ? Results.File(MatrizEnExcel.Crear(proyecto, reloj.GetLocalNow()), Excel, $"{codigo}-matriz.xlsx")
                : Results.NotFound())
            .WithTags("Documentos")
            .WithSummary("La matriz en Excel")
            .Produces<Stream>(contentType: Excel)
            .ProducesProblem(StatusCodes.Status404NotFound);

        rutas.MapGet("/api/proyectos/{codigo}/revision.docx", async (string codigo, BaseDeDatos datos, TimeProvider reloj) =>
            await datos.Proyectos.AsNoTracking().Include(p => p.Hallazgos).SingleOrDefaultAsync(p => p.Codigo == codigo) is { } proyecto
                ? Results.File(RevisionEnWord.Crear(proyecto, reloj.GetLocalNow()), Word, $"{codigo}-revision.docx")
                : Results.NotFound())
            .WithTags("Documentos")
            .WithSummary("La revisión en Word")
            .Produces<Stream>(contentType: Word)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
