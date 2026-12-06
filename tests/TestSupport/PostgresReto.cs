using DotNet.Testcontainers.Builders;
using Npgsql;
using Testcontainers.PostgreSql;

namespace TestSupport;

/// <summary>
/// PostgreSQL real con el MISMO script de inicio que docker-compose (db/init):
/// base "reto", un esquema y un usuario por servicio. Las contraseñas son aleatorias en cada ejecución.
/// </summary>
public sealed class PostgresReto : IAsyncDisposable
{
    private readonly string _password = Guid.NewGuid().ToString("N");
    private readonly PostgreSqlContainer _contenedor;

    public PostgresReto()
    {
        _contenedor = new PostgreSqlBuilder("postgres:17.12-alpine")
            .WithResourceMapping(
                FilePath.Of(Repositorio.Ruta("db/init/01-esquemas-y-usuarios.sh")),
                DirectoryPath.Of("/docker-entrypoint-initdb.d/"))
            .WithEnvironment("AUTH_DB_PASSWORD", _password)
            .WithEnvironment("CONTROL_DB_PASSWORD", _password)
            .WithEnvironment("CARGA_DB_PASSWORD", _password)
            .WithEnvironment("NOTIFICACION_DB_PASSWORD", _password)
            .Build();
    }

    public Task IniciarAsync(CancellationToken ct = default) => _contenedor.StartAsync(ct);

    /// <summary>Cadena de conexión a la base "reto" con el usuario de un servicio (control_svc, carga_svc...).</summary>
    public string CadenaPara(string usuario) =>
        new NpgsqlConnectionStringBuilder(_contenedor.GetConnectionString())
        {
            Database = "reto",
            Username = usuario,
            Password = _password,
            GssEncryptionMode = GssEncryptionMode.Disable,
        }.ConnectionString;

    public ValueTask DisposeAsync() => _contenedor.DisposeAsync();
}
