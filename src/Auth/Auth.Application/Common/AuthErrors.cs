using BuildingBlocks.Application.Results;

namespace Auth.Application.Common;

public static class AuthErrors
{
    public static readonly Error CredencialesInvalidas =
        Error.Unauthorized("auth.credenciales_invalidas", "Correo o contraseña incorrectos.");

    public static readonly Error RefreshInvalido =
        Error.Unauthorized("auth.refresh_invalido", "La sesión no es válida. Inicia sesión de nuevo.");
}
