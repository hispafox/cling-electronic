using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Cuaderno.Pruebas;

/// <summary>La API en memoria, con su propia base de datos y el reloj parado en el 11 de diciembre de 2026, a las 10:00.</summary>
public class FabricaApi : WebApplicationFactory<Program>
{
    private readonly string fichero = Path.Combine(AppContext.BaseDirectory, $"prueba-{Guid.NewGuid():N}.db");
    private readonly string registro = Path.Combine(AppContext.BaseDirectory, "logs", $"{Guid.NewGuid():N}-.log");

    public FakeTimeProvider Reloj { get; } = new(new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero));

    /// <summary>Lo que ha apuntado la aplicación en su fichero. Está completo después de cerrarla.</summary>
    public string Registro =>
        string.Concat(Directory.GetFiles(Path.GetDirectoryName(registro)!, $"{Path.GetFileNameWithoutExtension(registro)}*").Select(File.ReadAllText));

    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        constructor.UseSetting("ConnectionStrings:Cuaderno", $"Data Source={fichero}");
        constructor.UseSetting("Cartera", "");
        constructor.ConfigureTestServices(servicios => servicios.AddSingleton<TimeProvider>(Reloj));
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
    protected const string P101 = "/api/proyectos/P-101";

    protected readonly FabricaApi fabrica = new();
    protected readonly HttpClient cliente;

    protected PruebaDeApi() => cliente = fabrica.CreateClient();

    protected async Task ConDatos(Func<BaseDeDatos, Task> accion)
    {
        using var ambito = fabrica.Services.CreateScope();
        await accion(ambito.ServiceProvider.GetRequiredService<BaseDeDatos>());
    }

    protected static string Matriz => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "matriz.csv"));

    protected Task<HttpResponseMessage> Importar(string texto) =>
        cliente.PostAsync($"{P101}/importar", new StringContent(texto, Encoding.UTF8, "text/csv"));

    protected Task<JsonElement> Leer(string ruta) => cliente.GetFromJsonAsync<JsonElement>(ruta);

    protected static async Task<string> MotivoDel400(HttpResponseMessage respuesta)
    {
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        return (await respuesta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString()!;
    }

    protected static int[] Cifras(JsonElement recuento) =>
        [.. new[] { "total", "conEnsayo", "parcial", "sinEnsayo" }.Select(c => recuento.GetProperty(c).GetInt32())];

    public void Dispose()
    {
        cliente.Dispose();
        fabrica.Dispose();
        GC.SuppressFinalize(this);
    }
}
