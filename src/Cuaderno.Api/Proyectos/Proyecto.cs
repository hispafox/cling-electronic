namespace Cuaderno;

public class Proyecto
{
    public int Id { get; init; }
    public required string Codigo { get; init; }
    public required string Nombre { get; init; }
    public required string Fase { get; init; }
    public List<Requisito> Requisitos { get; } = [];
    public List<Hallazgo> Hallazgos { get; } = [];
}
