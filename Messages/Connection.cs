using System.Text.Json.Serialization;

namespace Messages;

public class Connection
{
    [JsonPropertyName("id")] 
    public string Id { get; init; } = null!;

    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}