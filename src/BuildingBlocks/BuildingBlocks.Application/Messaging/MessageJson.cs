using System.Text.Json;

namespace BuildingBlocks.Application.Messaging;

public static class MessageJson
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web);
}
