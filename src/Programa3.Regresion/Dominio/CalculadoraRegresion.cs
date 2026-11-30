namespace Programa3.Regresion.Dominio;

/// <summary>
/// Calcula regresión lineal y correlación.
/// </summary>
public static class CalculadoraRegresion
{
    public static ResultadoRegresion Calcular(
        ListaEnlazada datos, double xk)
    {
        ValidarDatos(datos, xk);

        double promedioX = datos.Average(p => p.X);
        double promedioY = datos.Average(p => p.Y);

        var (xx, yy, xy) = CalcularSumas(
            datos, promedioX, promedioY);

        if (xx <= 0 || yy <= 0)
        {
            throw new ArgumentException(
                "Los datos deben tener variación en X e Y.");
        }

        double beta1 = xy / xx;
        double beta0 = promedioY - beta1 * promedioX;
        double r = xy / Math.Sqrt(xx) / Math.Sqrt(yy);

        r = Math.Clamp(r, -1.0, 1.0);

        double yk = beta0 + beta1 * xk;

        if (!double.IsFinite(beta0) ||
            !double.IsFinite(beta1) ||
            !double.IsFinite(r) ||
            !double.IsFinite(yk))
        {
            throw new ArgumentException(
                "Los cálculos exceden el rango numérico.");
        }

        return CrearResultado(
            datos.Cantidad, beta0, beta1, r, xk, yk);
    }

    private static void ValidarDatos(
        ListaEnlazada datos, double xk)
    {
        if (datos.Cantidad < 2)
        {
            throw new ArgumentException(
                "Se necesitan al menos dos pares de datos.");
        }

        if (!double.IsFinite(xk) ||
            datos.Any(p => !double.IsFinite(p.X) ||
                           !double.IsFinite(p.Y)))
        {
            throw new ArgumentException(
                "Los valores deben ser números reales finitos.");
        }
    }

    private static (double xx, double yy, double xy)
        CalcularSumas(ListaEnlazada datos,
                      double promedioX,
                      double promedioY)
    {
        double xx = 0;
        double yy = 0;
        double xy = 0;

        foreach (ParDatos par in datos)
        {
            double dx = par.X - promedioX;
            double dy = par.Y - promedioY;

            xx += dx * dx;
            yy += dy * dy;
            xy += dx * dy;
        }

        if (!double.IsFinite(xx) ||
            !double.IsFinite(yy) ||
            !double.IsFinite(xy))
        {
            throw new ArgumentException(
                "Las sumatorias exceden el rango numérico.");
        }

        return (xx, yy, xy);
    }

    private static ResultadoRegresion CrearResultado(
        int n, double beta0, double beta1,
        double r, double xk, double yk)
    {
        return new ResultadoRegresion
        {
            N = n,
            Beta0 = beta0,
            Beta1 = beta1,
            R = r,
            R2 = r * r,
            Xk = xk,
            Yk = yk
        };
    }
}