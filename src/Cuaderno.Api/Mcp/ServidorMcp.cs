using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;

namespace Cuaderno;

public static class ServidorMcp
{
    private const string Instrucciones = """
        Cuaderno de proyecto guarda, de cada producto, sus requisitos, los ensayos que los demuestran y los hallazgos de sus revisiones.
        Los productos se citan por su código (P-201), los requisitos por su número (R-05) y los hallazgos por el suyo (H-01).
        Decidir un hallazgo no está entre las herramientas: lo hace una persona, en la pantalla, con su nombre. Puedes proponer la decisión y sus argumentos.
        Si una herramienta rechaza un cambio, es por una regla. Cuenta el motivo tal cual y no busques otra forma de guardarlo.
        El Excel y el Word se descargan de https://localhost:5001/api/proyectos/{código}/matriz.xlsx y https://localhost:5001/api/proyectos/{código}/revision.docx.
        """;

    // Los valores van con su nombre («SinEnsayo») y las tildes sin escapar, para que se lean bien.
    private static readonly JsonSerializerOptions Json = new(McpJsonUtilities.DefaultOptions)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static void AddServidorMcp(this IServiceCollection servicios) =>
        servicios.AddMcpServer(opciones =>
            {
                opciones.ServerInfo = new Implementation { Name = "cuaderno", Title = "Cuaderno de proyecto", Version = "1.0.0" };
                opciones.ServerInstructions = Instrucciones;
            })
            .WithHttpTransport()
            .WithTools<HerramientasMcp>(Json)
            // Una regla incumplida le llega a Claude con su motivo. El resto de los errores, sin detalles.
            .WithRequestFilters(filtros => filtros.AddCallToolFilter(siguiente => async (peticion, cancelar) =>
            {
                try
                {
                    return await siguiente(peticion, cancelar);
                }
                catch (ReglaIncumplida error)
                {
                    return new CallToolResult { IsError = true, Content = [new TextContentBlock { Text = error.Message }] };
                }
            }));
}
