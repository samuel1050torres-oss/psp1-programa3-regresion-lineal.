namespace Programa3.Regresion.Dominio;

/// <summary>
/// Contiene los resultados estadísticos.
/// </summary>
public class ResultadoRegresion
{
    public int N { get; init; }
    public double Beta0 { get; init; }
    public double Beta1 { get; init; }
    public double R { get; init; }
    public double R2 { get; init; }
    public double Xk { get; init; }
    public double Yk { get; init; }
}