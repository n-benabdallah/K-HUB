using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Data.Siren.Models;
public class Siege
{
    [JsonProperty("activite_principale")]
    [JsonPropertyName("activite_principale")]
    public string? ActivitePrincipale { get; set; }

    //[JsonProperty("activite_principale_registre_metier")]
    //[JsonPropertyName("activite_principale_registre_metier")]
    //public object? ActivitePrincipaleRegistreMetier { get; set; }

    [JsonProperty("annee_tranche_effectif_salarie")]
    [JsonPropertyName("annee_tranche_effectif_salarie")]
    public string? AnneeTrancheEffectifSalarie { get; set; }

    [JsonProperty("adresse")]
    [JsonPropertyName("adresse")]
    public string? Adresse { get; set; }

    [JsonProperty("caractere_employeur")]
    [JsonPropertyName("caractere_employeur")]
    public string? CaractereEmployeur { get; set; }

    [JsonProperty("cedex")]
    [JsonPropertyName("cedex")]
    public object? Cedex { get; set; }

    [JsonProperty("code_pays_etranger")]
    [JsonPropertyName("code_pays_etranger")]
    public string? CodePaysEtranger { get; set; }

    [JsonProperty("code_postal")]
    [JsonPropertyName("code_postal")]
    public string? CodePostal { get; set; }

    [JsonProperty("commune")]
    [JsonPropertyName("commune")]
    public string? Commune { get; set; }

    [JsonProperty("complement_adresse")]
    [JsonPropertyName("complement_adresse")]
    public string? ComplementAdresse { get; set; }

    //[JsonProperty("coordonnees")]
    //[JsonPropertyName("coordonnees")]
    //public string? Coordonnees { get; set; }

    [JsonProperty("date_creation")]
    [JsonPropertyName("date_creation")]
    public DateTime? DateCreation { get; set; }

    [JsonProperty("date_debut_activite")]
    [JsonPropertyName("date_debut_activite")]
    public DateTime? DateDebutActivite { get; set; }

    [JsonProperty("date_fermeture")]
    [JsonPropertyName("date_fermeture")]
    public DateTime? DateFermeture { get; set; }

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

    [JsonProperty("epci")]
    [JsonPropertyName("epci")]
    public string? Epci { get; set; }

    [JsonProperty("est_siege")]
    [JsonPropertyName("est_siege")]
    public bool? EstSiege { get; set; }

    [JsonProperty("etat_administratif")]
    [JsonPropertyName("etat_administratif")]
    public string? EtatAdministratif { get; set; }

    //[JsonProperty("geo_adresse")]
    //[JsonPropertyName("geo_adresse")]
    //public string? GeoAdresse { get; set; }

    [JsonProperty("geo_id")]
    [JsonPropertyName("geo_id")]
    public string? GeoId { get; set; }

    [JsonProperty("indice_repetition")]
    [JsonPropertyName("indice_repetition")]
    public object? IndiceRepetition { get; set; }

    [JsonProperty("latitude")]
    [JsonPropertyName("latitude")]
    public string? Latitude { get; set; }

    [JsonProperty("libelle_cedex")]
    [JsonPropertyName("libelle_cedex")]
    public object? LibelleCedex { get; set; }

    [JsonProperty("libelle_commune")]
    [JsonPropertyName("libelle_commune")]
    public string? LibelleCommune { get; set; }

    [JsonProperty("libelle_commune_etranger")]
    [JsonPropertyName("libelle_commune_etranger")]
    public object? LibelleCommuneEtranger { get; set; }

    [JsonProperty("libelle_pays_etranger")]
    [JsonPropertyName("libelle_pays_etranger")]
    public object? LibellePaysEtranger { get; set; }

    [JsonProperty("libelle_voie")]
    [JsonPropertyName("libelle_voie")]
    public string? LibelleVoie { get; set; }

    [JsonProperty("liste_enseignes")]
    [JsonPropertyName("liste_enseignes")]
    public List<string>? ListeEnseignes { get; set; }

    [JsonProperty("liste_finess")]
    [JsonPropertyName("liste_finess")]
    public List<string>? ListeFiness { get; set; }

    [JsonProperty("liste_id_bio")]
    [JsonPropertyName("liste_id_bio")]
    public List<string>? ListeIdBio { get; set; }

    [JsonProperty("liste_idcc")]
    [JsonPropertyName("liste_idcc")]
    public List<string>? ListeIdcc { get; set; }

    //[JsonProperty("liste_id_organisme_formation")]
    //[JsonPropertyName("liste_id_organisme_formation")]
    //public List<string>? ListeIdOrganismeFormation { get; set; }

    [JsonProperty("liste_rge")]
    [JsonPropertyName("liste_rge")]
    public List<string>? ListeRge { get; set; }

    [JsonProperty("liste_uai")]
    [JsonPropertyName("liste_uai")]
    public List<string>? ListeUai { get; set; }

    [JsonProperty("longitude")]
    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }

    [JsonProperty("nom_commercial")]
    [JsonPropertyName("nom_commercial")]
    public object? NomCommercial { get; set; }

    [JsonProperty("numero_voie")]
    [JsonPropertyName("numero_voie")]
    public string? NumeroVoie { get; set; }

    [JsonProperty("region")]
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonProperty("siret")]
    [JsonPropertyName("siret")]
    public string? Siret { get; set; }

    //[JsonProperty("statut_diffusion_etablissement")]
    //[JsonPropertyName("statut_diffusion_etablissement")]
    //public string? StatutDiffusionEtablissement { get; set; }

    [JsonProperty("tranche_effectif_salarie")]
    [JsonPropertyName("tranche_effectif_salarie")]
    public string? TrancheEffectifSalarie { get; set; }

    [JsonProperty("type_voie")]
    [JsonPropertyName("type_voie")]
    public string? TypeVoie { get; set; }
}