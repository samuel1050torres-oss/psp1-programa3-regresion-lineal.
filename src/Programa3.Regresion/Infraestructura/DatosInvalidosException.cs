namespace Programa3.Regresion.Infraestructura;

public class DatosInvalidosException : Exception
{
    public DatosInvalidosException(string mensaje)
        : base(mensaje)
    {
    }
}