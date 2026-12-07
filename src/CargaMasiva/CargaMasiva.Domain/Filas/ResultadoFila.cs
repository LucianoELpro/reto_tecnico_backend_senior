namespace CargaMasiva.Domain.Filas;

public abstract record ResultadoFila(int NumeroFila)
{
    public sealed record Valida(ProductoFila Producto) : ResultadoFila(Producto.NumeroFila);

    public sealed record Vacia(int Numero) : ResultadoFila(Numero);

    public sealed record Invalida(int Numero, string Motivo, FilaCruda Cruda) : ResultadoFila(Numero);
}
