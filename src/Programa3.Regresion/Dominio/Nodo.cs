namespace Programa3.Regresion.Dominio;

/// <summary>
/// Nodo de la lista enlazada de pares.
/// </summary>
public class Nodo
{
    public ParDatos Dato { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(ParDatos dato)
    {
        Dato = dato;
    }
}