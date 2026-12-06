using Auth.Domain.Usuarios;

namespace Auth.Tests.Domain;

public sealed class UsuarioTests
{
    [Fact]
    public void Usuario_NormalizaElCorreo()
    {
        new Usuario("  Ana@Reto.LOCAL ", "hash", []).Correo.ShouldBe("ana@reto.local");
    }

    [Fact]
    public void Usuario_PermisosRepetidos_SeGuardanUnaVez()
    {
        new Usuario("a@reto.local", "hash", [Permisos.CargasCrear, Permisos.CargasCrear]).Permisos.ShouldHaveSingleItem();
    }
}
