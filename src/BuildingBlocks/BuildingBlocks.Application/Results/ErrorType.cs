namespace BuildingBlocks.Application.Results;

/// <summary>Categoría del fallo. La capa web la traduce a un código HTTP.</summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Forbidden,
    Unauthorized,
    Unavailable,
}
