using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Security;

public interface IPasswordVerifier
{
    /// <summary>
    /// Recibe <paramref name="usuario"/> nulo cuando el correo no existe: la implementación debe
    /// hacer igual el cálculo costoso del hash, para que el tiempo de respuesta no revele qué correos existen.
    /// </summary>
    bool Verificar(Usuario? usuario, string password);
}
