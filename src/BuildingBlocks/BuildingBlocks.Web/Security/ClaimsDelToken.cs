using System.Security.Claims;

namespace BuildingBlocks.Web.Security;

/// <summary>Nombres de los claims que emite Auth y cómo leerlos.</summary>
public static class ClaimsDelToken
{
    public const string Correo = "email";

    public const string Permisos = "permisos";

    /// <summary>Correo del usuario autenticado. Las cargas se guardan a su nombre.</summary>
    public static string ObtenerCorreo(this ClaimsPrincipal usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        return usuario.FindFirst(Correo)?.Value
            ?? throw new InvalidOperationException("El token no trae el claim 'email'.");
    }
}
