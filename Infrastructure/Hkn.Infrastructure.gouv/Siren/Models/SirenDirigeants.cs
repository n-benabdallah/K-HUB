using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Data.Siren.Models;
public class SirenDirigeant//<T>
{
    [JsonProperty("type_dirigeant")]
    [JsonPropertyName("type_dirigeant")]
    public string? TypeDirigeant { get; set; }

    [JsonProperty("qualite")]
    [JsonPropertyName("qualite")]
    public string? Qualite { get; set; }

    //Personne Morale
    [JsonProperty("siren")]
    [JsonPropertyName("siren")]
    public string? Siren { get; set; }

    [JsonProperty("denomination")]
    [JsonPropertyName("denomination")]
    public string? Denomination { get; set; }

    //Personne Physique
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

    //public T? Personne { get; set; }
}
