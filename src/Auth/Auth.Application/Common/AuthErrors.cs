using BuildingBlocks.Application.Results;

namespace Auth.Application.Common;

public static class AuthErrors
{
    /// <summary>Mismo error para correo inexistente y contraseña incorrecta: no revela qué falló.</summary>
    public static readonly Error CredencialesInvalidas =
        Error.Unauthorized("auth.credenciales_invalidas", "Correo o contraseña incorrectos.");

    /// <summary>Mismo error para token desconocido, vencido o reutilizado.</summary>
    public static readonly Error RefreshInvalido =
        Error.Unauthorized("auth.refresh_invalido", "La sesión no es válida. Inicia sesión de nuevo.");
}
