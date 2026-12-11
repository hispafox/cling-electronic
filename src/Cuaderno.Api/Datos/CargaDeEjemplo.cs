using Microsoft.EntityFrameworkCore;

namespace Cuaderno;

/// <summary>El producto de ejemplo, con los hallazgos de su primera revisión. La matriz se importa desde la pantalla.</summary>
public static class CargaDeEjemplo
{
    public static async Task Aplicar(BaseDeDatos datos)
    {
        if (await datos.Proyectos.AnyAsync()) return;

        var proyecto = new Proyecto { Codigo = "P-101", Nombre = "Tostadora de dos ranuras", Fase = "Diseño" };
        proyecto.Hallazgos.AddRange(PrimeraRevision());
        datos.Proyectos.Add(proyecto);
        await datos.SaveChangesAsync();
    }

    private static List<Hallazgo> PrimeraRevision() =>
    [
        new()
        {
            Numero = "H-01",
            Frase = "El varistor no tiene un fusible de corriente delante",
            Tipo = TipoDeHallazgo.DudaTecnica,
            Gravedad = Gravedad.Bloquea,
            Donde = "diseño, 7.3, y esquema de la sección 5",
            QueSeVe = "VR1 va entre fase y neutro, detrás de F1, que es un fusible térmico. El aparato no lleva fusible de corriente propio.",
            Pregunta = "Si VR1 falla en cortocircuito, ¿basta con el magnetotérmico de la instalación?",
        },
        new()
        {
            Numero = "H-02",
            Frase = "Solo S1 puede apagar el elemento central",
            Tipo = TipoDeHallazgo.DudaTecnica,
            Gravedad = Gravedad.Bloquea,
            Donde = "diseño, 6.1 y 7.2, y esquema de la sección 5",
            QueSeVe = "K1 corta los laterales R1 y R3. R2 depende de S1, y si sus contactos se quedan pegados solo queda F1.",
            Pregunta = "¿Hace falta una segunda manera de cortar R2?",
            Requisito = "R-13",
        },
        new()
        {
            Numero = "H-03",
            Frase = "El esquema dibuja el elemento central con más resistencia de la calculada",
            Tipo = TipoDeHallazgo.Contradiccion,
            Gravedad = Gravedad.Corregir,
            Donde = "diseño, 8.1, y esquema de la sección 5",
            QueSeVe = "El cálculo dice que los 9,2 Ω de RT están dentro de los 117,6 Ω de R2. El esquema los dibuja en serie, con 117,6 Ω arriba y 9,2 Ω abajo, que suman 126,8 Ω.",
            Pregunta = "¿Se rotula el tramo de arriba con 108,4 Ω?",
        },
        new()
        {
            Numero = "H-04",
            Frase = "El nivel 7 con pan grande choca con el tiempo máximo",
            Tipo = TipoDeHallazgo.Contradiccion,
            Gravedad = Gravedad.Corregir,
            Donde = "diseño, 2.2 y 7.2",
            QueSeVe = "El nivel 7 llega a 240 s, el pan grande corrige ese tiempo y ningún ciclo puede pasar de 240 s.",
            Pregunta = "¿Se baja el nivel 7 o se sube el máximo?",
            Requisito = "R-08",
        },
        new()
        {
            Numero = "H-05",
            Frase = "El cable del escandallo no es el del diseño",
            Tipo = TipoDeHallazgo.Contradiccion,
            Gravedad = Gravedad.Corregir,
            Donde = "diseño, 8.3 y 9; escandallo, 1",
            QueSeVe = "El diseño pide 3 × 0,75 mm². La pieza con precio es de 3 × 1,5 mm², y el propio escandallo avisa de la diferencia.",
            Pregunta = "¿Se acepta el de 1,5 mm² para el prototipo?",
        },
        new()
        {
            Numero = "H-06",
            Frase = "Cuatro requisitos no tienen ensayo",
            Tipo = TipoDeHallazgo.Hueco,
            Gravedad = Gravedad.Corregir,
            Donde = "diseño, 10; matriz de trazabilidad",
            QueSeVe = "La luz de aviso (R-05), el botón de cancelar (R-06), el corte de los dos polos (R-11) y la bandeja recogemigas (R-14).",
            Pregunta = "¿Quién redacta esos cuatro ensayos?",
        },
        new()
        {
            Numero = "H-07",
            Frase = "El pan sigue tostándose mientras suenan los pitidos",
            Tipo = TipoDeHallazgo.DudaTecnica,
            Gravedad = Gravedad.Observacion,
            Donde = "diseño, 6.3",
            QueSeVe = "El aviso suena antes de soltar el carro, con S1 cerrado y los elementos calientes.",
            Pregunta = "¿Se descuenta del tiempo de tostado lo que duran los pitidos?",
            Requisito = "R-04",
        },
        new()
        {
            Numero = "H-08",
            Frase = "El relé del escandallo no es el del diseño",
            Tipo = TipoDeHallazgo.Contradiccion,
            Gravedad = Gravedad.Observacion,
            Donde = "diseño, 8.3 y 9; escandallo, 1",
            QueSeVe = "El diseño pide un contacto de 5 A y la pieza con precio es de 10 A.",
            Pregunta = "¿Se actualiza la lista de componentes a 10 A?",
        },
    ];
}
