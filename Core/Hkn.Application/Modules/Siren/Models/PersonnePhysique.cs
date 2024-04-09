using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Application.Modules.Siren.Models;
public class PersonnePhysique
{
    [JsonProperty("nom")]
    [JsonPropertyName("nom")]
    public string? Nom { get; set; }

    [JsonProperty("prenoms")]
    [JsonPropertyName("prenoms")]
    public string? Prenoms { get; set; }

    [JsonProperty("annee_de_naissance")]
    [JsonPropertyName("annee_de_naissance")]
    public string? AnneeNaissance { get; set; }

    [JsonProperty("date_de_naissance")]
    [JsonPropertyName("date_de_naissance")]
    public string? DateNaissance { get; set; }

    [JsonProperty("nationalite")]
    [JsonPropertyName("nationalite")]
    public string? Nationalite { get; set; }
}
