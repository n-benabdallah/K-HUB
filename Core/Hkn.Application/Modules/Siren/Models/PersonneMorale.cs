using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Application.Modules.Siren.Models;
public class PersonneMorale
{
    [JsonProperty("siren")]
    [JsonPropertyName("siren")]
    public string? Siren { get; set; }

    [JsonProperty("denomination")]
    [JsonPropertyName("denomination")]
    public string? Denomination { get; set; }
}
