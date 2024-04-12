using Hkn.Application.Modules.Siren.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Data.Siren.Models;
public class SirenResult
{
    [JsonProperty("siren")]
    [JsonPropertyName("siren")]
    public string? Siren { get; set; }

    [JsonProperty("nom_complet")]
    [JsonPropertyName("nom_complet")]
    public string? NomComplet { get; set; }

    [JsonProperty("nom_raison_sociale")]
    [JsonPropertyName("nom_raison_sociale")]
    public string? NomRaisonSociale { get; set; }

    [JsonProperty("sigle")]
    [JsonPropertyName("sigle")]
    public object? Sigle { get; set; }

    [JsonProperty("nombre_etablissements")]
    [JsonPropertyName("nombre_etablissements")]
    public int? NombreEtablissements { get; set; }

    [JsonProperty("nombre_etablissements_ouverts")]
    [JsonPropertyName("nombre_etablissements_ouverts")]
    public int? NombreEtablissementsOuverts { get; set; }

    [JsonProperty("siege")]
    [JsonPropertyName("siege")]
    public SirenSiege? Siege { get; set; }

    [JsonProperty("activite_principale")]
    [JsonPropertyName("activite_principale")]
    public string? ActivitePrincipale { get; set; }

    [JsonProperty("categorie_entreprise")]
    [JsonPropertyName("categorie_entreprise")]
    public string? CategorieEntreprise { get; set; }

    [JsonProperty("caractere_employeur")]
    [JsonPropertyName("caractere_employeur")]
    public string? CaractereEmployeur { get; set; }

    [JsonProperty("annee_categorie_entreprise")]
    [JsonPropertyName("annee_categorie_entreprise")]
    public string? AnneeCategorieEntreprise { get; set; }

    [JsonProperty("date_creation")]
    [JsonPropertyName("date_creation")]
    public DateTime? DateCreation { get; set; }

    [JsonProperty("date_fermeture")]
    [JsonPropertyName("date_fermeture")]
    public DateTime? DateFermeture { get; set; }

    [JsonProperty("date_mise_a_jour")]
    [JsonPropertyName("date_mise_a_jour")]
    public DateTime? DateMiseAJour { get; set; }

    [JsonProperty("date_mise_a_jour_insee")]
    [JsonPropertyName("date_mise_a_jour_insee")]
    public DateTime? DateMiseAJourInsee { get; set; }

    [JsonProperty("date_mise_a_jour_rne")]
    [JsonPropertyName("date_mise_a_jour_rne")]
    public DateTime? DateMiseAJourRne { get; set; }

    [JsonProperty("dirigeants")]
    [JsonPropertyName("dirigeants")]
    public List<SirenDirigeant>? Dirigeants { get; set; }

    [JsonProperty("etat_administratif")]
    [JsonPropertyName("etat_administratif")]
    public string? EtatAdministratif { get; set; }

    [JsonProperty("nature_juridique")]
    [JsonPropertyName("nature_juridique")]
    public string? NatureJuridique { get; set; }

    [JsonProperty("section_activite_principale")]
    [JsonPropertyName("section_activite_principale")]
    public string? SectionActivitePrincipale { get; set; }

    [JsonProperty("tranche_effectif_salarie")]
    [JsonPropertyName("tranche_effectif_salarie")]
    public string? TrancheEffectifSalarie { get; set; }

    [JsonProperty("annee_tranche_effectif_salarie")]
    [JsonPropertyName("annee_tranche_effectif_salarie")]
    public string? AnneeTrancheEffectifSalarie { get; set; }

    [JsonProperty("statut_diffusion")]
    [JsonPropertyName("statut_diffusion")]
    public string? StatutDiffusion { get; set; }

    [JsonProperty("matching_etablissements")]
    [JsonPropertyName("matching_etablissements")]
    public List<SirenEtablissement>? MatchingEtablissements { get; set; }

    [JsonProperty("finances")]
    [JsonPropertyName("finances")]
    public JObject? Finances { get; set; }

    public List<SirenFinanceParAnnee>? FinancesParAnnee { get; set; }

    //[JsonProperty("complements")]
    //[JsonPropertyName("complements")]
    //public Complements Complements { get; set; }
}