using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Cuaderno.Pruebas;

/// <summary>Serilog usa un registro para todo el proceso: con varias API a la vez, lo de una acaba en el fichero de otra.</summary>
[CollectionDefinition(nameof(SinOtrasApi), DisableParallelization = true)]
public class SinOtrasApi;

/// <summary>Lo que ayuda a trabajar con la API: su documentación, el control de salud y el registro.</summary>
[Collection(nameof(SinOtrasApi))]
public class HerramientasDeLaApiPruebas : PruebaDeApi
{
    [Fact]
    public async Task Cada_ruta_sale_documentada_con_su_grupo_su_resumen_y_lo_que_devuelve()
    {
        var documento = await cliente.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var operaciones = documento.GetProperty("paths").EnumerateObject()
            .SelectMany(ruta => ruta.Value.EnumerateObject().Select(o => (Nombre: $"{o.Name} {ruta.Name}", o.Value)))
            .ToList();

        Assert.NotEmpty(operaciones);
        Assert.All(operaciones, o =>
        {
            Assert.True(o.Value.TryGetProperty("summary", out _), $"{o.Nombre} no tiene resumen");
            Assert.DoesNotContain("Cuaderno.Api", o.Value.GetProperty("tags").EnumerateArray().Select(t => t.GetString()));
            Assert.True(o.Value.GetProperty("responses").GetProperty("200").TryGetProperty("content", out _), $"{o.Nombre} no dice qué devuelve");
        });
    }

    [Fact]
    public async Task Scalar_enseña_la_API()
    {
        var respuesta = await cliente.GetAsync("/scalar/");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains("Cuaderno de proyecto", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task El_control_de_salud_mira_la_base_de_datos() =>
        Assert.Equal("Healthy", await cliente.GetStringAsync("/health"));

    [Fact]
    public async Task El_registro_apunta_cada_petición_y_por_qué_no_se_guarda()
    {
        var respuesta = await cliente.PostAsync("/api/proyectos/P-101/importar", new StringContent("", Encoding.UTF8, "text/csv"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        fabrica.Dispose();

        Assert.Contains("No se guarda: El fichero está vacío.", fabrica.Registro.Replace("\"", ""));
        Assert.Contains("HTTP POST /api/proyectos/P-101/importar responded 400", fabrica.Registro.Replace("\"", ""));
        Assert.DoesNotContain("[ERR]", fabrica.Registro);
    }
}
