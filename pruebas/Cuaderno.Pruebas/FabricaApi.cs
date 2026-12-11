using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cuaderno.Pruebas;

/// <summary>La API en memoria, con su propia base de datos.</summary>
public class FabricaApi : WebApplicationFactory<Program>
{
    private readonly string fichero = Path.Combine(AppContext.BaseDirectory, $"prueba-{Guid.NewGuid():N}.db");
    private readonly string registro = Path.Combine(AppContext.BaseDirectory, "logs", $"{Guid.NewGuid():N}-.log");

    /// <summary>Lo que ha apuntado la aplicación en su fichero. Está completo después de cerrarla.</summary>
    public string Registro =>
        string.Concat(Directory.GetFiles(Path.GetDirectoryName(registro)!, $"{Path.GetFileNameWithoutExtension(registro)}*").Select(File.ReadAllText));

    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        constructor.UseSetting("ConnectionStrings:Cuaderno", $"Data Source={fichero}");
        // Con UseSetting no vale: deja vacías las secciones de en medio, y Serilog no encuentra el destino.
        constructor.ConfigureAppConfiguration(configuracion =>
            configuracion.AddInMemoryCollection([new("Serilog:WriteTo:1:Args:path", registro)]));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(fichero);
    }
}

/// <summary>Cada prueba arranca con el P-101 recién creado, sin requisitos, así ninguna depende de otra.</summary>
public abstract class PruebaDeApi : IDisposable
{
    protected readonly FabricaApi fabrica = new();
    protected readonly HttpClient cliente;

    protected PruebaDeApi() => cliente = fabrica.CreateClient();

    protected async Task ConDatos(Func<BaseDeDatos, Task> accion)
    {
        using var ambito = fabrica.Services.CreateScope();
        await accion(ambito.ServiceProvider.GetRequiredService<BaseDeDatos>());
    }

    public void Dispose()
    {
        cliente.Dispose();
        fabrica.Dispose();
        GC.SuppressFinalize(this);
    }
}
