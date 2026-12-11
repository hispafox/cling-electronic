namespace Cuaderno;

public static class Fechas
{
    public static string Dia(this DateTimeOffset fecha) => fecha.ToString("dd'/'MM'/'yyyy");

    public static string ConHora(this DateTimeOffset fecha) => $"{fecha.Dia()} a las {fecha:HH':'mm}";
}
