using Xunit;
using Programa3.Regresion.Dominio;

namespace Programa3.Regresion.Tests;

public class CalculadoraRegresionTests
{
    private ListaEnlazada CrearDatos()
    {
        ListaEnlazada datos = new();

        datos.Agregar(new ParDatos(1, 2));
        datos.Agregar(new ParDatos(2, 4));
        datos.Agregar(new ParDatos(3, 6));

        return datos;
    }

    [Fact]
    public void CalculaBeta0()
    {
        var resultado = CalculadoraRegresion.Calcular(
            CrearDatos(), 5);

        Assert.Equal(0, resultado.Beta0, 6);
    }

    [Fact]
    public void CalculaBeta1()
    {
        var resultado = CalculadoraRegresion.Calcular(
            CrearDatos(), 5);

        Assert.Equal(2, resultado.Beta1, 6);
    }

    [Fact]
    public void CalculaCorrelacion()
    {
        var resultado = CalculadoraRegresion.Calcular(
            CrearDatos(), 5);

        Assert.Equal(1, resultado.R, 6);
    }

    [Fact]
    public void CalculaDeterminacion()
    {
        var resultado = CalculadoraRegresion.Calcular(
            CrearDatos(), 5);

        Assert.Equal(1, resultado.R2, 6);
    }

    [Fact]
    public void CalculaPrediccion()
    {
        var resultado = CalculadoraRegresion.Calcular(
            CrearDatos(), 5);

        Assert.Equal(10, resultado.Yk, 6);
    }

    [Fact]
    public void DatosInsuficientes_GeneraError()
    {
        ListaEnlazada datos = new();

        datos.Agregar(new ParDatos(1, 2));

        Assert.Throws<ArgumentException>(
            () => CalculadoraRegresion.Calcular(datos, 5));
    }

    [Fact]
    public void VarianzaCero_GeneraError()
    {
        ListaEnlazada datos = new();

        datos.Agregar(new ParDatos(1, 2));
        datos.Agregar(new ParDatos(1, 4));

        Assert.Throws<ArgumentException>(
            () => CalculadoraRegresion.Calcular(datos, 5));
    }

    [Fact]
    public void CorrelacionNegativa()
    {
        ListaEnlazada datos = new();

        datos.Agregar(new ParDatos(1, 6));
        datos.Agregar(new ParDatos(2, 4));
        datos.Agregar(new ParDatos(3, 2));

        var resultado =
            CalculadoraRegresion.Calcular(datos, 5);

        Assert.Equal(-1, resultado.R, 6);
    }
}