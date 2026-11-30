using Xunit;
using Programa3.Regresion.Dominio;

namespace Programa3.Regresion.Tests;

public class CasosOficialesTests
{
    private readonly double[] proxy =
    {
        130, 650, 99, 150, 128,
        302, 95, 945, 368, 961
    };

    private readonly double[] plan =
    {
        163, 765, 141, 166, 137,
        355, 136, 1206, 433, 1130
    };

    private readonly double[] real =
    {
        186, 699, 132, 272, 291,
        331, 199, 1890, 788, 1601
    };

    private readonly double[] horas =
    {
        15.0, 69.9, 6.5, 22.4, 28.4,
        65.9, 19.4, 198.7, 38.8, 138.2
    };

    private void Verificar(
        double[] x, double[] y,
        double beta0, double beta1,
        double r, double r2, double yk)
    {
        ListaEnlazada datos = new();

        for (int i = 0; i < x.Length; i++)
        {
            datos.Agregar(new ParDatos(x[i], y[i]));
        }

        var resultado =
            CalculadoraRegresion.Calcular(datos, 386);

        Assert.Equal(10, resultado.N);

        Assert.InRange(
            Math.Abs(resultado.Beta0 - beta0), 0, 0.01);

        Assert.InRange(
            Math.Abs(resultado.Beta1 - beta1), 0, 0.0001);

        Assert.InRange(
            Math.Abs(resultado.R - r), 0, 0.0001);

        Assert.InRange(
            Math.Abs(resultado.R2 - r2), 0, 0.0001);

        Assert.InRange(
            Math.Abs(resultado.Yk - yk), 0, 0.01);
    }

    [Fact]
    public void CasoOficial1()
    {
        Verificar(proxy, real,
            -22.55, 1.7279, 0.9545, 0.9111, 644.429);
    }

    [Fact]
    public void CasoOficial2()
    {
        Verificar(proxy, horas,
            -4.039, 0.1681, 0.9333, 0.8711, 60.858);
    }

    [Fact]
    public void CasoOficial3()
    {
        Verificar(plan, real,
            -23.92, 1.43097, 0.9631, 0.9276, 528.4294);
    }

    [Fact]
    public void CasoOficial4()
    {
        Verificar(plan, horas,
            -4.604, 0.140164, 0.9480, 0.8988, 49.4994);
    }
}