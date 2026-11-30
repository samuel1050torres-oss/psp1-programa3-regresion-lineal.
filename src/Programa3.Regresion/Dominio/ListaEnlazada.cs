using System.Collections;

namespace Programa3.Regresion.Dominio;

/// <summary>
/// Almacena pares de datos en una lista propia.
/// </summary>
public class ListaEnlazada : IEnumerable<ParDatos>
{
    private Nodo? primero;
    private Nodo? ultimo;

    public int Cantidad { get; private set; }

    public void Agregar(ParDatos dato)
    {
        Nodo nuevo = new(dato);

        if (primero == null)
        {
            primero = nuevo;
        }
        else
        {
            ultimo!.Siguiente = nuevo;
        }

        ultimo = nuevo;
        Cantidad++;
    }

    public IEnumerator<ParDatos> GetEnumerator()
    {
        Nodo? actual = primero;

        while (actual != null)
        {
            yield return actual.Dato;
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}