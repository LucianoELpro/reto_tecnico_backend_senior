using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Messaging.RabbitMq.Conexion;

public sealed class RabbitMqOptions
{
    public const string Seccion = "RabbitMq";

    [Required]
    public string Host { get; init; } = "localhost";

    [Range(1, 65535)]
    public int Puerto { get; init; } = 5672;

    [Required]
    public string Usuario { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    public string VirtualHost { get; init; } = "/";
}
