namespace Cuaderno.Pruebas;

public class ImportarMatrizPruebas
{
    private const string Cabecera =
        "Requisito;Qué tiene que cumplir;De dónde sale;Sección del diseño;Componentes;Ensayo previsto (sección 10);Estado;Qué falta;Evidencia";

    private static List<Requisito> Leer(params string[] lineas) =>
        ImportarMatriz.Leer(string.Join("\r\n", [Cabecera, .. lineas]), []);

    private static string MotivoDe(params string[] lineas) =>
        Assert.Throws<ReglaIncumplida>(() => Leer(lineas)).Message;

    [Fact]
    public void Un_texto_con_punto_y_coma_entre_comillas_entra_entero()
    {
        var requisito = Assert.Single(Leer("R-01;\"Suena un pitido; después, otro\";Seguridad;7;BZ1;;Sin ensayo;;Pendiente"));

        Assert.Equal("Suena un pitido; después, otro", requisito.Texto);
        Assert.Equal("Seguridad", requisito.Origen);
    }

    [Fact]
    public void Un_punto_y_coma_sin_comillas_avisa_de_que_sobran_columnas() =>
        Assert.Contains("Línea 2: sobran columnas", MotivoDe("R-01;Suena;Seguridad;7;BZ1;;Sin ensayo;Falta una cosa; y otra;Pendiente"));

    [Fact]
    public void Unas_comillas_sin_cerrar_no_se_tragan_el_resto()
    {
        var motivo = MotivoDe(
            "R-01;Suena un pitido;Seguridad;7;BZ1;Oírlo;Parcial;\"Falta medirlo;Pendiente",
            "R-02;Se enciende una luz;Seguridad;7;H1;;Sin ensayo;;Pendiente");

        Assert.Contains("Línea 2: las comillas no están bien puestas", motivo);
    }

    [Fact]
    public void El_ensayo_previsto_entra_como_un_ensayo_pendiente()
    {
        var requisitos = Leer(
            "R-01;Suena un pitido;Seguridad;7;BZ1;Oírlo;Con ensayo;;Pendiente",
            "R-02;Se enciende una luz;Seguridad;7;H1;;Sin ensayo;;Pendiente");

        var ensayo = Assert.Single(requisitos[0].Ensayos);
        Assert.Equal("Oírlo", ensayo.Metodo);
        Assert.Equal(Resultado.Pendiente, ensayo.Resultado);
        Assert.Empty(requisitos[1].Ensayos);
    }

    [Theory]
    [InlineData("R-02;Algo;Seguridad;7;H1;;A medias;;", "R-02 tiene un estado que no existe: «A medias»")]
    [InlineData("R-02;Algo;Seguridad;7;H1;;Con ensayo;;", "R-02 no tiene ningún ensayo")]
    [InlineData("R-02;Algo;Seguridad;7;H1;Mirarla;Parcial;;", "R-02 es parcial: escribe qué falta")]
    [InlineData("R-02;;Seguridad;7;H1;;Sin ensayo;;", "R-02 no dice qué tiene que cumplir")]
    [InlineData(";Algo;Seguridad;7;H1;;Sin ensayo;;", "falta el número")]
    [InlineData("R-01;Algo;Seguridad;7;H1;;Sin ensayo;;", "el número R-01 está repetido")]
    public void RN_06_una_linea_mala_dice_cual_es_y_por_que(string lineaMala, string motivo) =>
        Assert.Contains($"Línea 3: {motivo}", MotivoDe("R-01;Suena;Seguridad;7;BZ1;;Sin ensayo;;", lineaMala));

    [Theory]
    [InlineData("")]
    [InlineData("\r\n")]
    public void Un_fichero_vacio_se_rechaza(string texto) =>
        Assert.Equal("El fichero está vacío.", Assert.Throws<ReglaIncumplida>(() => ImportarMatriz.Leer(texto, [])).Message);

    [Fact]
    public void Un_fichero_con_solo_la_cabecera_se_rechaza() =>
        Assert.Equal("El fichero solo tiene la cabecera.", MotivoDe());

    [Fact]
    public void Si_faltan_columnas_dice_cuales()
    {
        var error = Assert.Throws<ReglaIncumplida>(() => ImportarMatriz.Leer("Requisito;Estado\r\nR-01;Sin ensayo", []));

        Assert.StartsWith("Línea 1: faltan las columnas Qué tiene que cumplir, De dónde sale", error.Message);
        Assert.Contains("CSV UTF-8", error.Message);
    }
}
