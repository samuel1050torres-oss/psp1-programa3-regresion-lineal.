using System.Globalization;
using Programa3.Regresion.Dominio;

namespace Programa3.Regresion.Presentacion;

/// <summary>
/// Gestiona la interacción con el usuario.
/// </summary>
public class ConsolaUI
{
    private readonly TextReader entrada;
    private readonly TextWriter salida;

    public ConsolaUI(
        TextReader entrada, TextWriter salida)
    {
        this.entrada = entrada;
        this.salida = salida;
    }

    public void MostrarEncabezado()
    {
        salida.WriteLine(
            "========================================");
        salida.WriteLine(" PSP1 - PROGRAMA 3");
        salida.WriteLine(" REGRESION LINEAL Y CORRELACION");
        salida.WriteLine(
            "========================================");
    }

    public string PedirRuta()
    {
        salida.WriteLine("Ingrese la ruta del archivo:");

        return entrada.ReadLine()?.Trim().Trim('"') ?? "";
    }

    public string PedirXk()
    {
        salida.WriteLine("Ingrese el valor de Xk:");

        return entrada.ReadLine() ?? "";
    }

    public void MostrarResultado(
        ResultadoRegresion resultado)
    {
        salida.WriteLine();
        salida.WriteLine("------------ RESULTADOS ------------");

        salida.WriteLine(
            $"Cantidad de pares: {resultado.N}");

        MostrarValor("Beta 0", resultado.Beta0);
        MostrarValor("Beta 1", resultado.Beta1);
        MostrarValor("r", resultado.R);
        MostrarValor("r²", resultado.R2);
        MostrarValor("Xk", resultado.Xk);
        MostrarValor("Yk", resultado.Yk);

        salida.WriteLine("------------------------------------");
        salida.WriteLine("Cálculos realizados correctamente.");
    }

    private void MostrarValor(string nombre, double valor)
    {
        salida.WriteLine(
            $"{nombre}: " +
            valor.ToString("F4",
                CultureInfo.InvariantCulture));
    }

    public void MostrarError(string mensaje)
    {
        salida.WriteLine($"ERROR: {mensaje}");
    }
}