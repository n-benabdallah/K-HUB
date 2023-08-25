using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models.Sirene;

public class Header
{
    [JsonPropertyName("statut")]
    public int Statut { get; set; }

    [JsonPropertyName("message")]
    public required string Message { get; set; }
}
