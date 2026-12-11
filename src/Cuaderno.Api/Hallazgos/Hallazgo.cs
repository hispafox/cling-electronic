namespace Cuaderno;

public enum Gravedad { Bloquea, Corregir, Observacion }

public enum TipoDeHallazgo { Contradiccion, Hueco, DudaTecnica }

public class Hallazgo
{
    public int Id { get; init; }
    public int ProyectoId { get; init; }
    public required string Numero { get; init; }
    public required string Frase { get; init; }
    public TipoDeHallazgo Tipo { get; init; }
    public Gravedad Gravedad { get; init; }
    public required string Donde { get; init; }
    public required string QueSeVe { get; init; }
    public required string Pregunta { get; init; }

    /// <summary>El número del requisito al que afecta, si afecta a uno.</summary>
    public string? Requisito { get; init; }

    public string? Decision { get; private set; }
    public string? DecididoPor { get; private set; }
    public DateTimeOffset? DecididoEl { get; private set; }

    /// <summary>RN-05. Una decisión lleva siempre quién la toma y cuándo.</summary>
    public void Decidir(string? decision, string? persona, DateTimeOffset ahora)
    {
        if (string.IsNullOrWhiteSpace(decision)) throw new ReglaIncumplida("Elige una decisión.");
        if (string.IsNullOrWhiteSpace(persona)) throw new ReglaIncumplida("Escribe quién toma la decisión.");

        Decision = decision.Trim();
        DecididoPor = persona.Trim();
        DecididoEl = ahora;
    }
}

public static class TextosDeHallazgo
{
    public static string Texto(this Gravedad gravedad) => gravedad switch
    {
        Gravedad.Bloquea => "Bloquea",
        Gravedad.Corregir => "Corregir",
        _ => "Observación",
    };

    public static string Texto(this TipoDeHallazgo tipo) => tipo switch
    {
        TipoDeHallazgo.Contradiccion => "Contradicción",
        TipoDeHallazgo.Hueco => "Hueco",
        _ => "Duda técnica",
    };
}
