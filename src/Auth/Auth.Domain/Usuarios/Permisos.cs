namespace Auth.Domain.Usuarios;

/// <summary>Catálogo de permisos que Auth puede otorgar. Viajan en el claim "permisos" del JWT.</summary>
public static class Permisos
{
    public const string CargasCrear = "cargas:crear";
}
