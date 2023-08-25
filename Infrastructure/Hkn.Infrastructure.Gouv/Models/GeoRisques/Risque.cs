using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.Models.GeoRisques;

internal class Risque
{
    [JsonPropertyName("code_insee")]
    public required string CodeInsee { get; set; }

    [JsonPropertyName("libelle_commune")]
    public required string LibelleCommune { get; set; }

    [JsonPropertyName("code_zone")]
    public string? CodeZone { get; set; }

    [JsonPropertyName("zone_sismicite")]
    public string? ZoneSismicite { get; set; }
}
