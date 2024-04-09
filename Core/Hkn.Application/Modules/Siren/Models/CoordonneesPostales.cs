using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Models;
public class CoordonneesPostales
{
    // TODO : tout virer et laisser adresse ? virer adresse car doublon ? laisser les deux ?
    [JsonProperty("numero_voie")]
    public string? NumeroVoie { get; set; }

    [JsonProperty("type_voie")]
    public string? TypeVoie { get; set; }

    [JsonProperty("libelle_voie")]
    public string? LibelleVoie { get; set; }

    [JsonProperty("complement_adresse")]
    public string? ComplementAdresse { get; set; }

    [JsonProperty("commune")]
    public string? Commune { get; set; }

    [JsonProperty("code_postal")]
    public string? CodePostal { get; set; }

    [JsonProperty("libelle_commune")]
    public string? LibelleCommune { get; set; }

    [JsonProperty("cedex")]
    public object? Cedex { get; set; }

    [JsonProperty("code_pays_etranger")]
    public string? CodePaysEtranger { get; set; }

    [JsonProperty("adresse")]
    public string? Adresse { get; set; }
}
