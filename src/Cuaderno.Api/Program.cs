using System.Text.Json.Serialization;
using Cuaderno;
using Microsoft.EntityFrameworkCore;

var constructor = WebApplication.CreateBuilder(args);

constructor.Services.AddSingleton(TimeProvider.System);
constructor.Services.AddProblemDetails();
constructor.Services.AddExceptionHandler<ExplicarRegla>();
// Un cuerpo que no se puede leer es un 400 también en desarrollo.
constructor.Services.Configure<RouteHandlerOptions>(opciones => opciones.ThrowOnBadRequest = false);
constructor.Services.AddDbContext<BaseDeDatos>((servicios, opciones) =>
    opciones.UseSqlite(servicios.GetRequiredService<IConfiguration>().GetConnectionString("Cuaderno")));
constructor.Services.ConfigureHttpJsonOptions(opciones =>
    opciones.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

var aplicacion = constructor.Build();

using (var ambito = aplicacion.Services.CreateScope())
{
    var datos = ambito.ServiceProvider.GetRequiredService<BaseDeDatos>();
    await datos.Database.MigrateAsync();
    await CargaDeEjemplo.Aplicar(datos);
    // Con «Cartera» vacía en la configuración, la aplicación arranca solo con el P-101.
    if (aplicacion.Configuration["Cartera"] is { Length: > 0 } cartera)
        await CargaDeCartera.Aplicar(datos, Path.Combine(AppContext.BaseDirectory, cartera));
}

aplicacion.UseExceptionHandler();
aplicacion.UseStatusCodePages();

aplicacion.MapearProyectos();
aplicacion.MapearRequisitos();
aplicacion.MapearHallazgos();
aplicacion.MapearDocumentos();

aplicacion.Run();
