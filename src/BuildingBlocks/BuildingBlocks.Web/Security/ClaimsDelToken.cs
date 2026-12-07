using System.Security.Claims;

namespace BuildingBlocks.Web.Security;

public static class ClaimsDelToken
{
    public const string Correo = "email";

    public const string Permisos = "permisos";

    public static string ObtenerCorreo(this ClaimsPrincipal usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        return usuario.FindFirst(Correo)?.Value
            ?? throw new InvalidOperationException("El token no trae el claim 'email'.");
    }
}
