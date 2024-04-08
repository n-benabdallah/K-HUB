using Newtonsoft.Json;

namespace Hkn.Application.Modules.Siren.Models;
public class Etablissement
{
    //[JsonProperty("siren")]
    //public string Siren { get; set; }

    //[JsonProperty("nic")]
    //public string Nic { get; set; }

    [JsonProperty("siret")]
    public string? Siret { get; set; }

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

    //[JsonProperty("etablissement_siege")]
    //public string EtablissementSiege { get; set; }

    [JsonProperty("date_creation")]
    public DateTime? DateCreation { get; set; }

    [JsonProperty("date_debut_activite")]
    public DateTime? DateDebutActivite { get; set; }

    //[JsonProperty("date_dernier_traitement")]
    //public DateTime? DateDernierTraitement { get; set; }

    [JsonProperty("unite_legale", ReferenceLoopHandling = ReferenceLoopHandling.Ignore)]
    public UniteLegale? UniteLegale { get; set; }
}
