using Hkn.Infrastructure.Data.Siren.Models;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Hkn.Application.Modules.Siren.Models;
public class Siege : Etablissement
{
    //[JsonProperty("activite_principale_registre_metier")]
    //[JsonPropertyName("activite_principale_registre_metier")]
    //public object? ActivitePrincipaleRegistreMetier { get; set; }

    [JsonProperty("cedex")]
    [JsonPropertyName("cedex")]
    public object? Cedex { get; set; }

    [JsonProperty("code_pays_etranger")]
    [JsonPropertyName("code_pays_etranger")]
    public string? CodePaysEtranger { get; set; }

    [JsonProperty("complement_adresse")]
    [JsonPropertyName("complement_adresse")]
    public string? ComplementAdresse { get; set; }

    //[JsonProperty("coordonnees")]
    //[JsonPropertyName("coordonnees")]
    //public string? Coordonnees { get; set; }

    [JsonProperty("date_mise_a_jour")]
    [JsonPropertyName("date_mise_a_jour")]
    public DateTime? DateMiseAJour { get; set; }

    //[JsonProperty("date_mise_a_jour_insee")]
    //[JsonPropertyName("date_mise_a_jour_insee")]
    //public DateTime? DateMiseAJourInsee { get; set; }

    [JsonProperty("departement")]
    [JsonPropertyName("departement")]
    public string? Departement { get; set; }

    [JsonProperty("distribution_speciale")]
    [JsonPropertyName("distribution_speciale")]
    public object? DistributionSpeciale { get; set; }

    //[JsonProperty("geo_adresse")]
    //[JsonPropertyName("geo_adresse")]
    //public string? GeoAdresse { get; set; }

    [JsonProperty("indice_repetition")]
    [JsonPropertyName("indice_repetition")]
    public object? IndiceRepetition { get; set; }

    [JsonProperty("libelle_cedex")]
    [JsonPropertyName("libelle_cedex")]
    public object? LibelleCedex { get; set; }

    [JsonProperty("libelle_commune_etranger")]
    [JsonPropertyName("libelle_commune_etranger")]
    public object? LibelleCommuneEtranger { get; set; }

    [JsonProperty("libelle_pays_etranger")]
    [JsonPropertyName("libelle_pays_etranger")]
    public object? LibellePaysEtranger { get; set; }

    [JsonProperty("libelle_voie")]
    [JsonPropertyName("libelle_voie")]
    public string? LibelleVoie { get; set; }

    [JsonProperty("numero_voie")]
    [JsonPropertyName("numero_voie")]
    public string? NumeroVoie { get; set; }

    [JsonProperty("type_voie")]
    [JsonPropertyName("type_voie")]
    public string? TypeVoie { get; set; }
}
