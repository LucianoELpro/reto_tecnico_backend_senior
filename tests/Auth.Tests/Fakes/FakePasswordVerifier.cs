using Auth.Application.Abstractions.Security;
using Auth.Domain.Usuarios;

namespace Auth.Tests.Fakes;

internal sealed class FakePasswordVerifier : IPasswordVerifier
{
    public const string PasswordCorrecta = "Correcta123!";

    public int Llamadas { get; private set; }

    public bool Verificar(Usuario? usuario, string password)
    {
        Llamadas++;
        return usuario is not null && password == PasswordCorrecta;
    }
}
