namespace Programa3.Regresion.Dominio;

/// <summary>
/// Representa un par de valores reales X e Y.
/// </summary>
public class ParDatos
{
    public double X { get; }
    public double Y { get; }

    public ParDatos(double x, double y)
    {
        X = x;
        Y = y;
    }
}