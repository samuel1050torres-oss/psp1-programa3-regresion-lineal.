using Xunit;
using Programa3.Regresion.Infraestructura;

namespace Programa3.Regresion.Tests;

public class LectorArchivoDatosTests
{
    [Fact]
    public void ArchivoValido_LeePares()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "1,2\n3,4");

            var datos = LectorArchivoDatos.Leer(ruta);

            Assert.Equal(2, datos.Cantidad);
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Fact]
    public void IgnoraLineasVacias()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "1,2\n\n3,4");

            var datos = LectorArchivoDatos.Leer(ruta);

            Assert.Equal(2, datos.Cantidad);
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Fact]
    public void ArchivoInexistente_GeneraError()
    {
        string ruta = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid().ToString());

        Assert.Throws<FileNotFoundException>(
            () => LectorArchivoDatos.Leer(ruta));
    }

    [Fact]
    public void DatosIncorrectos_GeneraError()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "1,abc");

            Assert.Throws<DatosInvalidosException>(
                () => LectorArchivoDatos.Leer(ruta));
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Fact]
    public void InterpretaPuntoDecimal()
    {
        string ruta = Path.GetTempFileName();

        try
        {
            File.WriteAllText(ruta, "1.5,2.8");

            var datos = LectorArchivoDatos.Leer(ruta);

            Assert.Equal(1.5, datos.First().X, 6);
            Assert.Equal(2.8, datos.First().Y, 6);
        }
        finally
        {
            File.Delete(ruta);
        }
    }
}