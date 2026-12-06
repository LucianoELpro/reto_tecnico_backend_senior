namespace TestSupport;

/// <summary>Ubica archivos del repositorio (scripts, muestras) desde la carpeta bin de las pruebas.</summary>
public static class Repositorio
{
    public static string Ruta(string relativa)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "RetoTecnico.slnx")))
        {
            dir = dir.Parent;
        }

        return dir is null
            ? throw new InvalidOperationException("No se encontró la raíz del repositorio (RetoTecnico.slnx).")
            : Path.Combine(dir.FullName, relativa);
    }
}
