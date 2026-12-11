namespace Cuaderno;

public class Proyecto
{
    public int Id { get; init; }
    public required string Codigo { get; init; }
    public required string Nombre { get; init; }
    public required string Fase { get; init; }
    public List<Requisito> Requisitos { get; } = [];
    public List<Hallazgo> Hallazgos { get; } = [];

    /// <summary>RN-01. El número es el siguiente al último, así que ninguno se reutiliza.</summary>
    public Hallazgo ApuntarHallazgo(HallazgoNuevo nuevo)
    {
        var ultimo = Hallazgos.Select(h => int.Parse(h.Numero[2..])).DefaultIfEmpty().Max();
        var hallazgo = new Hallazgo
        {
            Numero = $"H-{ultimo + 1:00}",
            Frase = Escrito(nuevo.Frase, "Escribe el hallazgo en una frase."),
            Tipo = nuevo.Tipo ?? throw new ReglaIncumplida("Elige el tipo de hallazgo."),
            Gravedad = nuevo.Gravedad ?? throw new ReglaIncumplida("Elige la gravedad."),
            Donde = Escrito(nuevo.Donde, "Escribe dónde está: el documento y la sección."),
            QueSeVe = Escrito(nuevo.QueSeVe, "Escribe qué se ve."),
            Pregunta = Escrito(nuevo.Pregunta, "Escribe una pregunta para el equipo."),
            Requisito = Existente(nuevo.Requisito),
        };
        Hallazgos.Add(hallazgo);
        return hallazgo;
    }

    private static string Escrito(string? texto, string motivo) =>
        string.IsNullOrWhiteSpace(texto) ? throw new ReglaIncumplida(motivo) : texto.Trim();

    private string? Existente(string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;

        return Requisitos.Find(r => r.Numero == numero.Trim())?.Numero
            ?? throw new ReglaIncumplida($"{numero.Trim()} no está entre los requisitos de {Codigo}.");
    }
}
