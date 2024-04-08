using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Application.Modules.Siren.Models;
public class Dirigeant
{
    [JsonProperty("siren")]
    [JsonPropertyName("siren")]
    public string? Siren { get; set; }

    [JsonProperty("denomination")]
    [JsonPropertyName("denomination")]
    public string? Denominationen { get; set; }

    [JsonProperty("qualite")]
    [JsonPropertyName("qualite")]
    public string? Qualite { get; set; }

    [JsonProperty("type_dirigeant")]
    [JsonPropertyName("type_dirigeant")]
    public string? PersonneMorale { get; set; }
}
