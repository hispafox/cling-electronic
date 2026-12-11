using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Cuaderno;

/// <summary>Lo que Claude puede hacer con la aplicación. Usa el mismo código que las rutas, así que valen las mismas reglas.</summary>
[McpServerToolType]
public class HerramientasMcp(BaseDeDatos datos)
{
    private const string ElProducto = "Código del producto, por ejemplo P-201";
    private const string ElRequisito = "Número del requisito, por ejemplo R-05";

    [McpServerTool(Name = "productos", Title = "Ver los productos", ReadOnly = true)]
    [Description("Lista los productos con su fase, cuántos requisitos tienen, cuántos están sin ensayo, cuántos no cumplen y cuántos hallazgos los bloquean.")]
    public async Task<IEnumerable<ProyectoEnLista>> Productos(
        [Description("Parte del nombre o del código. Sin esto, salen todos")] string? buscar = null,
        [Description("Idea, Diseño, Prototipo, Validación o Producción")] string? fase = null) =>
        (await ProyectosRutas.Lista(datos))
            .Where(p => $"{p.Codigo} {p.Nombre}".Contains(buscar ?? "", StringComparison.CurrentCultureIgnoreCase))
            .Where(p => string.IsNullOrEmpty(fase) || p.Fase.Equals(fase, StringComparison.CurrentCultureIgnoreCase));

    [McpServerTool(Name = "requisitos", Title = "Ver los requisitos de un producto", ReadOnly = true)]
    [Description("Lista los requisitos de un producto con su ensayo, su cobertura y su resultado. El recuento es siempre el del producto entero.")]
    public async Task<ListaDeRequisitos> Requisitos(
        [Description(ElProducto)] string producto,
        [Description("Solo los que tienen esta cobertura")] Cobertura? cobertura = null,
        [Description("Solo los que tienen este resultado")] Resultado? resultado = null)
    {
        var lista = await RequisitosRutas.Lista(datos, producto, cobertura, null) ?? throw NoEsta(producto);
        return lista with { Requisitos = lista.Requisitos.Where(r => resultado is null || r.Resultado == resultado) };
    }

    [McpServerTool(Name = "ficha", Title = "Ver la ficha de un requisito", ReadOnly = true)]
    [Description("Enseña un requisito entero: de dónde sale, qué sección y qué componentes lo resuelven, sus ensayos con su evidencia y sus hallazgos abiertos.")]
    public async Task<FichaDeRequisito> Ficha([Description(ElProducto)] string producto, [Description(ElRequisito)] string requisito) =>
        await RequisitosRutas.Ficha(datos, await Buscar(producto, requisito));

    [McpServerTool(Name = "hallazgos", Title = "Ver los hallazgos de un producto", ReadOnly = true)]
    [Description("Lista los hallazgos de la revisión de un producto, de mayor a menor gravedad, con su decisión si la tienen.")]
    public async Task<IEnumerable<HallazgoEnLista>> Hallazgos(
        [Description(ElProducto)] string producto,
        [Description("Con true, solo los que siguen sin decidir")] bool soloSinDecidir = false)
    {
        var proyecto = await datos.Proyectos.AsNoTracking().Include(p => p.Hallazgos).SingleOrDefaultAsync(p => p.Codigo == producto)
            ?? throw NoEsta(producto);
        return proyecto.Hallazgos.Where(h => !soloSinDecidir || h.Decision is null).EnOrden().Select(HallazgoEnLista.De);
    }

    [McpServerTool(Name = "nuevo_ensayo", Title = "Añadir un ensayo", Destructive = false)]
    [Description("Añade a un requisito un ensayo, que queda pendiente de hacer. Devuelve la ficha, con el id del ensayo.")]
    public async Task<FichaDeRequisito> NuevoEnsayo(
        [Description(ElProducto)] string producto,
        [Description(ElRequisito)] string requisito,
        [Description("Cómo se hace el ensayo, en una frase")] string metodo) =>
        await Guardar(await Buscar(producto, requisito), r => r.AñadirEnsayo(metodo));

    [McpServerTool(Name = "anotar_ensayo", Title = "Anotar el resultado de un ensayo")]
    [Description("Anota el resultado de un ensayo que ya se ha hecho. Sobrescribe lo que hubiera. No inventes el resultado: tiene que dártelo quien ha hecho el ensayo.")]
    public async Task<FichaDeRequisito> AnotarEnsayo(
        [Description(ElProducto)] string producto,
        [Description(ElRequisito)] string requisito,
        [Description("El id del ensayo, que sale en la ficha")] int ensayo,
        Resultado resultado,
        [Description("El día en que se hizo, como 2026-12-11")] DateOnly? fecha = null,
        [Description("Dónde está la prueba: el informe, la foto o la medida")] string? evidencia = null)
    {
        var ficha = await Buscar(producto, requisito);
        var elegido = ficha.Ensayos.Find(e => e.Id == ensayo) ?? throw new McpException($"{requisito} no tiene ningún ensayo con el id {ensayo}.");
        return await Guardar(ficha, _ => elegido.Anotar(resultado, fecha, evidencia));
    }

    [McpServerTool(Name = "cambiar_cobertura", Title = "Cambiar la cobertura de un requisito")]
    [Description("Marca un requisito como con ensayo, parcial o sin ensayo. Si una regla no lo permite, contesta por qué.")]
    public async Task<FichaDeRequisito> CambiarCobertura(
        [Description(ElProducto)] string producto,
        [Description(ElRequisito)] string requisito,
        Cobertura cobertura,
        [Description("Obligatorio si es parcial: qué falta para completarlo")] string? queFalta = null) =>
        await Guardar(await Buscar(producto, requisito), r => r.CambiarCobertura(cobertura, queFalta));

    [McpServerTool(Name = "apuntar_hallazgo", Title = "Apuntar un hallazgo", Destructive = false)]
    [Description("Apunta algo que se ha visto al revisar un producto. Queda sin decidir.")]
    public async Task<HallazgoEnLista> ApuntarHallazgo(
        [Description(ElProducto)] string producto,
        [Description("El hallazgo, en una frase")] string frase,
        TipoDeHallazgo tipo,
        Gravedad gravedad,
        [Description("El documento y la sección")] string donde,
        [Description("Qué se ve, con sus datos")] string queSeVe,
        [Description("La pregunta que tiene que contestar el equipo")] string pregunta,
        [Description("El número del requisito al que afecta, si afecta a uno")] string? requisito = null)
    {
        var proyecto = await datos.Proyectos.Include(p => p.Requisitos).Include(p => p.Hallazgos).SingleOrDefaultAsync(p => p.Codigo == producto)
            ?? throw NoEsta(producto);
        var hallazgo = proyecto.ApuntarHallazgo(new HallazgoNuevo(frase, tipo, gravedad, donde, queSeVe, pregunta, requisito));
        await datos.SaveChangesAsync();
        return HallazgoEnLista.De(hallazgo);
    }

    private async Task<Requisito> Buscar(string producto, string requisito) =>
        await RequisitosRutas.Buscar(datos, producto, requisito) ?? throw new McpException($"No hay ningún requisito {requisito} en el producto {producto}.");

    private async Task<FichaDeRequisito> Guardar(Requisito requisito, Action<Requisito> cambio)
    {
        cambio(requisito);
        await datos.SaveChangesAsync();
        return await RequisitosRutas.Ficha(datos, requisito);
    }

    private static McpException NoEsta(string producto) => new($"No hay ningún producto con el código {producto}.");
}
