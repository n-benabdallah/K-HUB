using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models;

public class Geometry
{
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    [JsonPropertyName("coordinates")]
    public required double[] Coordinates { get; set; }
}
