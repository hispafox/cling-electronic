using Microsoft.AspNetCore.Diagnostics;

namespace Cuaderno;

/// <summary>Algo que no se puede guardar, con el motivo escrito para quien usa la aplicación.</summary>
public class ReglaIncumplida(string motivo) : Exception(motivo);

/// <summary>Convierte una regla incumplida en un 400, con el motivo en «detail», que es lo que enseña la pantalla.</summary>
public class ExplicarRegla(ILogger<ExplicarRegla> registro) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancelar)
    {
        if (error is not ReglaIncumplida) return false;

        registro.LogInformation("No se guarda: {Motivo}", error.Message);
        await Results.Problem(title: "No se puede guardar", detail: error.Message, statusCode: StatusCodes.Status400BadRequest)
            .ExecuteAsync(contexto);
        return true;
    }
}
