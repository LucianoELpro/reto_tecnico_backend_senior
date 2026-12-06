namespace CargaMasiva.Domain.Filas.Reglas;

/// <summary>
/// Una regla de limpieza o validación (patrón Estrategia). Agregar una regla es agregar una clase,
/// sin tocar las demás (abierto/cerrado).
/// </summary>
public interface IReglaFila
{
    /// <summary>Limpia la fila. Devuelve el motivo si la fila queda inválida, o null si todo bien.</summary>
    string? Aplicar(FilaEnLimpieza fila);
}
