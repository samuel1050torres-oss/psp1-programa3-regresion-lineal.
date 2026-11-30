using Xunit;

namespace Programa3.Regresion.Tests;

public class AplicacionTests
{
    [Fact]
    public void ArchivoInexistente_RetornaUno()
    {
        using var entrada = new StringReader("");
        using var salida = new StringWriter();

        string ruta = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid().ToString());

        int codigo = Aplicacion.Ejecutar(
            new[] { ruta, "386" }, entrada, salida);

        Assert.Equal(1, codigo);
        Assert.Contains("ERROR", salida.ToString());
    }

    [Fact]
    public void XkIncorrecto_RetornaUno()
    {
        using var entrada = new StringReader("");
        using var salida = new StringWriter();

        int codigo = Aplicacion.Ejecutar(
            new[] { "datos.txt", "abc" },
            entrada, salida);

        Assert.Equal(1, codigo);
    }

    [Fact]
    public void DatosValidos_RetornaCero()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "1,2\n2,4\n3,6");

            using var entrada = new StringReader("");
            using var salida = new StringWriter();

            int codigo = Aplicacion.Ejecutar(
                new[] { ruta, "5" }, entrada, salida);

            Assert.Equal(0, codigo);
            Assert.Contains(
                "Yk: 10.0000", salida.ToString());
        }
        finally
        {
            File.Delete(ruta);
        }
    }
}