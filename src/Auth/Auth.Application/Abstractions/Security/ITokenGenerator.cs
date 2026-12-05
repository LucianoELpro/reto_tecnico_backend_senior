using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Security;

public interface ITokenGenerator
{
    /// <summary>JWT firmado con los claims del usuario.</summary>
    TokenAcceso GenerarAcceso(Usuario usuario);

    /// <summary>Valor aleatorio criptográficamente seguro; se entrega al cliente en claro.</summary>
    string GenerarRefresh();

    /// <summary>Hash del refresh token; es lo único que se guarda en la base.</summary>
    string Hashear(string refreshToken);
}
