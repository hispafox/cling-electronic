using System.Text.Json.Serialization;
using Cuaderno;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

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
constructor.Services.AddOpenApi();
constructor.Services.AddServidorMcp();
constructor.Services.AddHealthChecks().AddDbContextCheck<BaseDeDatos>();
// Qué se apunta y dónde está en «Serilog», en appsettings.json.
constructor.Services.AddSerilog((servicios, registro) => registro
    .ReadFrom.Configuration(servicios.GetRequiredService<IConfiguration>())
    .ReadFrom.Services(servicios));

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

// Va primero para apuntar la respuesta que sale de verdad, también la de un error.
aplicacion.UseSerilogRequestLogging();
aplicacion.UseExceptionHandler();
aplicacion.UseStatusCodePages();

aplicacion.MapHealthChecks("/health");
aplicacion.MapMcp("/mcp");
if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.MapOpenApi();
    aplicacion.MapScalarApiReference(opciones => opciones.WithTitle("Cuaderno de proyecto"));
}

aplicacion.MapearProyectos();
aplicacion.MapearRequisitos();
aplicacion.MapearHallazgos();
aplicacion.MapearDocumentos();

aplicacion.Run();
