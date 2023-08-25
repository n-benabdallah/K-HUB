using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class Response
{
    [JsonPropertyName("header")]
    public required Header Header { get; set; }

    [JsonPropertyName("uniteLegale")]
    public required UniteLegale UniteLegale { get; set; }
}