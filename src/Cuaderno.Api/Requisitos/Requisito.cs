namespace Cuaderno;

public enum Cobertura { SinEnsayo, Parcial, ConEnsayo }

public enum Resultado { Pendiente, Cumple, NoCumple }

public class Requisito
{
    public int Id { get; init; }
    public int ProyectoId { get; init; }
    public required string Numero { get; init; }
    public required string Texto { get; init; }
    public required string Origen { get; init; }
    public string Seccion { get; init; } = "";
    public string Componentes { get; init; } = "";
    public Cobertura Cobertura { get; private set; }
    public string QueFalta { get; private set; } = "";
    public List<Ensayo> Ensayos { get; } = [];

    /// <summary>RN-04. Se mira primero lo que falla. Sin ensayos no hay resultado.</summary>
    public Resultado? Resultado =>
        Ensayos.Count == 0 ? null
        : Ensayos.Any(e => e.Resultado == Cuaderno.Resultado.NoCumple) ? Cuaderno.Resultado.NoCumple
        : Ensayos.Any(e => e.Resultado == Cuaderno.Resultado.Pendiente) ? Cuaderno.Resultado.Pendiente
        : Cuaderno.Resultado.Cumple;

    public void CambiarCobertura(Cobertura cobertura, string? queFalta)
    {
        // RN-02
        if (cobertura != Cobertura.SinEnsayo && Ensayos.Count == 0)
            throw new ReglaIncumplida($"{Numero} no tiene ningún ensayo. Añade uno antes de marcarlo como «{cobertura.Texto()}».");

        // RN-03
        if (cobertura == Cobertura.Parcial && string.IsNullOrWhiteSpace(queFalta))
            throw new ReglaIncumplida($"{Numero} es parcial: escribe qué falta para completarlo.");

        Cobertura = cobertura;
        QueFalta = queFalta?.Trim() ?? "";
    }

    public void AñadirEnsayo(string? metodo)
    {
        if (string.IsNullOrWhiteSpace(metodo))
            throw new ReglaIncumplida("Escribe cómo se hace el ensayo.");

        Ensayos.Add(new Ensayo { Metodo = metodo.Trim() });
    }
}

public class Ensayo
{
    public int Id { get; init; }
    public int RequisitoId { get; init; }
    public required string Metodo { get; init; }
    public Resultado Resultado { get; private set; }
    public DateOnly? Fecha { get; private set; }
    public string Evidencia { get; private set; } = "";

    public void Anotar(Resultado resultado, DateOnly? fecha, string? evidencia)
    {
        Resultado = resultado;
        Fecha = fecha;
        Evidencia = evidencia?.Trim() ?? "";
    }
}

public static class TextosDeRequisito
{
    public static string Texto(this Cobertura cobertura) => cobertura switch
    {
        Cobertura.ConEnsayo => "Con ensayo",
        Cobertura.Parcial => "Parcial",
        _ => "Sin ensayo",
    };
}
