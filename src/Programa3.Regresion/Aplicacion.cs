using System.Globalization;
using Programa3.Regresion.Dominio;
using Programa3.Regresion.Infraestructura;
using Programa3.Regresion.Presentacion;

namespace Programa3.Regresion;

/// <summary>
/// Coordina la ejecución del programa.
/// </summary>
public static class Aplicacion
{
    public static int Ejecutar(
        string[] args,
        TextReader entrada,
        TextWriter salida)
    {
        ConsolaUI interfaz = new(entrada, salida);
        interfaz.MostrarEncabezado();

        string ruta = args.Length > 0
            ? args[0]
            : interfaz.PedirRuta();

        string valorXk = args.Length > 1
            ? args[1]
            : interfaz.PedirXk();

        try
        {
            double xk = ConvertirXk(valorXk);

            var datos = LectorArchivoDatos.Leer(ruta);

            var resultado =
                CalculadoraRegresion.Calcular(datos, xk);

            interfaz.MostrarResultado(resultado);

            return 0;
        }
        catch (Exception ex) when (
            ex is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or DatosInvalidosException)
        {
            interfaz.MostrarError(ex.Message);
            return 1;
        }
    }

    private static double ConvertirXk(string texto)
    {
        if (!double.TryParse(
            texto, NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double xk) || !double.IsFinite(xk))
        {
            throw new ArgumentException(
                "El valor Xk debe ser un número real.");
        }

        return xk;
    }
}