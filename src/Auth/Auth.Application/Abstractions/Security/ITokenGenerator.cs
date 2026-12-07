using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Security;

public interface ITokenGenerator
{
    TokenAcceso GenerarAcceso(Usuario usuario);

    string GenerarRefresh();

    string Hashear(string refreshToken);
}
