using Microsoft.EntityFrameworkCore;

namespace Cuaderno.Pruebas;

public class ReglasDeRequisitoPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 11);

    private static Requisito Nuevo(params Resultado[] resultados)
    {
        var requisito = new Requisito { Numero = "R-05", Texto = "Al terminar se enciende una luz", Origen = "Lo pidió el grupo" };
        foreach (var resultado in resultados)
        {
            requisito.AñadirEnsayo("Mirar la luz al acabar un ciclo");
            requisito.Ensayos[^1].Anotar(resultado, Hoy, "");
        }
        return requisito;
    }

    [Theory]
    [InlineData(Cobertura.ConEnsayo)]
    [InlineData(Cobertura.Parcial)]
    public void RN_02_sin_ensayos_no_se_puede_marcar_como_cubierto(Cobertura cobertura)
    {
        var requisito = Nuevo();

        var error = Assert.Throws<ReglaIncumplida>(() => requisito.CambiarCobertura(cobertura, "Falta medirla"));

        Assert.Contains("R-05 no tiene ningún ensayo", error.Message);
        Assert.Equal(Cobertura.SinEnsayo, requisito.Cobertura);
    }

    [Fact]
    public void RN_02_con_un_ensayo_si_se_puede()
    {
        var requisito = Nuevo(Resultado.Pendiente);

        requisito.CambiarCobertura(Cobertura.ConEnsayo, null);

        Assert.Equal(Cobertura.ConEnsayo, requisito.Cobertura);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void RN_03_un_parcial_sin_decir_que_falta_se_rechaza(string? queFalta)
    {
        var error = Assert.Throws<ReglaIncumplida>(() => Nuevo(Resultado.Pendiente).CambiarCobertura(Cobertura.Parcial, queFalta));

        Assert.Contains("escribe qué falta", error.Message);
    }

    [Fact]
    public void RN_03_un_parcial_que_dice_que_falta_se_guarda()
    {
        var requisito = Nuevo(Resultado.Pendiente);

        requisito.CambiarCobertura(Cobertura.Parcial, " Falta medir el brillo ");

        Assert.Equal(Cobertura.Parcial, requisito.Cobertura);
        Assert.Equal("Falta medir el brillo", requisito.QueFalta);
    }

    [Theory]
    [InlineData(Resultado.NoCumple, Resultado.Cumple, Resultado.NoCumple, Resultado.Pendiente)]
    [InlineData(Resultado.Pendiente, Resultado.Cumple, Resultado.Pendiente)]
    [InlineData(Resultado.Cumple, Resultado.Cumple, Resultado.Cumple)]
    public void RN_04_el_resultado_sale_de_los_ensayos(Resultado esperado, params Resultado[] ensayos) =>
        Assert.Equal(esperado, Nuevo(ensayos).Resultado);

    [Fact]
    public void RN_04_sin_ensayos_no_hay_resultado() => Assert.Null(Nuevo().Resultado);

    [Fact]
    public void Un_ensayo_sin_metodo_se_rechaza() =>
        Assert.Throws<ReglaIncumplida>(() => Nuevo().AñadirEnsayo(" "));
}

public class NumeroUnicoPruebas : PruebaDeApi
{
    private static Requisito Uno(string numero) => new() { Numero = numero, Texto = "Algo que cumplir", Origen = "Seguridad" };

    [Fact]
    public Task RN_01_dos_numeros_distintos_se_guardan() => ConDatos(async datos =>
    {
        (await datos.Proyectos.SingleAsync()).Requisitos.AddRange([Uno("R-01"), Uno("R-02")]);
        await datos.SaveChangesAsync();

        Assert.Equal(2, await datos.Requisitos.CountAsync());
    });

    [Fact]
    public Task RN_01_el_mismo_numero_en_un_proyecto_se_rechaza() => ConDatos(async datos =>
    {
        (await datos.Proyectos.SingleAsync()).Requisitos.AddRange([Uno("R-01"), Uno("R-01")]);

        await Assert.ThrowsAsync<DbUpdateException>(() => datos.SaveChangesAsync());
    });

    [Fact]
    public Task RN_01_el_mismo_numero_en_otro_proyecto_vale() => ConDatos(async datos =>
    {
        var otro = new Proyecto { Codigo = "P-102", Nombre = "Otro producto", Fase = "Diseño" };
        datos.Proyectos.Add(otro);
        otro.Requisitos.Add(Uno("R-01"));
        (await datos.Proyectos.SingleAsync()).Requisitos.Add(Uno("R-01"));
        await datos.SaveChangesAsync();

        Assert.Equal(2, await datos.Requisitos.CountAsync());
    });
}
