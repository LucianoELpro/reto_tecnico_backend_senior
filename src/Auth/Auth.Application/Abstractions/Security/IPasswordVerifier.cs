using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Security;

public interface IPasswordVerifier
{
    bool Verificar(Usuario? usuario, string password);
}
