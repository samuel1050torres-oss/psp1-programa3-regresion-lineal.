using System.Globalization;
using Programa3.Regresion.Dominio;

namespace Programa3.Regresion.Infraestructura;

/// <summary>
/// Lee archivos con pares de valores X e Y.
/// </summary>
public static class LectorArchivoDatos
{
    public static ListaEnlazada Leer(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException(
                "No se encontró el archivo. Verifique la ruta.");
        }

        ListaEnlazada datos = new();
        int numeroLinea = 0;

        foreach (string linea in File.ReadLines(ruta))
        {
            numeroLinea++;

            if (string.IsNullOrWhiteSpace(linea))
                continue;

            datos.Agregar(
                InterpretarLinea(linea, numeroLinea));
        }

        return datos;
    }

    private static ParDatos InterpretarLinea(
        string linea, int numeroLinea)
    {
        string[] partes = linea.Split(',');

        if (partes.Length != 2 ||
            !ConvertirNumero(partes[0], out double x) ||
            !ConvertirNumero(partes[1], out double y))
        {
            throw new DatosInvalidosException(
                $"Datos incorrectos en la línea {numeroLinea}.");
        }

        return new ParDatos(x, y);
    }

    private static bool ConvertirNumero(
        string texto, out double numero)
    {
        return double.TryParse(
            texto,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out numero)
            && double.IsFinite(numero);
    }
}