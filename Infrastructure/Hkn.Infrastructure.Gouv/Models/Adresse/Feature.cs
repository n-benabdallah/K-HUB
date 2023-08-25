using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models.Adresse;


public class Feature
{
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    [JsonPropertyName("geometry")]
    public required Geometry Geometry { get; set; }

    [JsonPropertyName("properties")]
    public required Properties Properties { get; set; }
}
