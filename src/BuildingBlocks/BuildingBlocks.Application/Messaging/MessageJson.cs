using System.Text.Json;

namespace BuildingBlocks.Application.Messaging;

/// <summary>Formato único de los mensajes entre servicios: JSON en camelCase ({ "idCarga": 1, ... }).</summary>
public static class MessageJson
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web);
}
