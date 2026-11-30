using Xunit;
using Programa3.Regresion.Dominio;

namespace Programa3.Regresion.Tests;

public class ListaEnlazadaTests
{
    [Fact]
    public void ListaNueva_EstaVacia()
    {
        ListaEnlazada lista = new();

        Assert.Equal(0, lista.Cantidad);
        Assert.Empty(lista);
    }

    [Fact]
    public void AgregarPar_AumentaCantidad()
    {
        ListaEnlazada lista = new();

        lista.Agregar(new ParDatos(1, 2));

        Assert.Equal(1, lista.Cantidad);
    }

    [Fact]
    public void ConservaOrdenDeLosPares()
    {
        ListaEnlazada lista = new();

        lista.Agregar(new ParDatos(1, 2));
        lista.Agregar(new ParDatos(3, 4));

        Assert.Equal(
            new double[] { 1, 3 },
            lista.Select(p => p.X).ToArray());
    }
}