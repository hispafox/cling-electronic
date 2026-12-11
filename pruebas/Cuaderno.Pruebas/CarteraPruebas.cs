using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace Cuaderno.Pruebas;

/// <summary>La aplicación tal como arranca de verdad, con los cuarenta productos. Se carga una vez para todas las pruebas.</summary>
public class FabricaConCartera : FabricaApi
{
    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        base.ConfigureWebHost(constructor);
        constructor.UseSetting("Cartera", "cartera");
    }
}

public class CarteraPruebas(FabricaConCartera fabrica) : IClassFixture<FabricaConCartera>
{
    private static int Suma(JsonElement productos, Func<JsonElement, int> cifra) => productos.EnumerateArray().Sum(cifra);

    private async Task<JsonElement> Leer(string ruta) =>
        JsonDocument.Parse(await fabrica.CreateClient().GetStringAsync(ruta)).RootElement;

    [Fact]
    public async Task Arranca_con_los_cuarenta_productos_y_el_P_101_vacío()
    {
        var productos = await Leer("/api/proyectos");

        Assert.Equal(41, productos.GetArrayLength());
        Assert.Equal("P-101", productos[0].GetProperty("codigo").GetString());
        Assert.Equal(0, productos[0].GetProperty("recuento").GetProperty("total").GetInt32());
        Assert.Equal(1400, Suma(productos, p => p.GetProperty("recuento").GetProperty("total").GetInt32()));
    }

    [Fact]
    public async Task Las_cifras_de_la_lista_coinciden_con_las_de_cada_producto()
    {
        var producto = (await Leer("/api/proyectos")).EnumerateArray().Single(p => p.GetProperty("codigo").GetString() == "P-201");
        var lista = await Leer("/api/proyectos/P-201/requisitos");
        var hallazgos = await Leer("/api/proyectos/P-201/hallazgos");

        Assert.Equal(lista.GetProperty("recuento").GetRawText(), producto.GetProperty("recuento").GetRawText());
        Assert.Equal(
            lista.GetProperty("requisitos").EnumerateArray().Count(r => r.GetProperty("resultado").ToString() == "NoCumple"),
            producto.GetProperty("noCumplen").GetInt32());
        Assert.Equal(
            hallazgos.EnumerateArray().Count(h => h.GetProperty("gravedad").GetString() == "Bloquea" && h.GetProperty("decision").ValueKind == JsonValueKind.Null),
            producto.GetProperty("bloquean").GetInt32());
    }

    [Fact]
    public async Task No_se_carga_dos_veces()
    {
        var opciones = new DbContextOptionsBuilder<BaseDeDatos>().UseSqlite("Data Source=:memory:").Options;
        await using var datos = new BaseDeDatos(opciones);
        await datos.Database.OpenConnectionAsync();
        await datos.Database.MigrateAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "cartera");

        await CargaDeCartera.Aplicar(datos, carpeta);
        await CargaDeCartera.Aplicar(datos, carpeta);

        Assert.Equal(40, await datos.Proyectos.CountAsync());
    }
}
