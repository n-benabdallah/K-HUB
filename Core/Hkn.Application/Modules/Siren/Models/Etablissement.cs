namespace Hkn.Application.Modules.Siren.Models;
public class Etablissement
{
    //public const string EtatAdministratifActive = "Active";
    //public const string EtatAdministratifCessee = "Cessée";

    public ActivitePrincipale? ActivitePrincipale { get; set; }
    public string? AnneeTrancheEffectifSalarie { get; set; }
    public string? Adresse { get; set; }
    //public string? CaractereEmployeur { get; set; }
    public string? CodePostal { get; set; }
    public string? Commune { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? DebutActiviteDate { get; set; }
    public DateTime? FermetureDate { get; set; }
    public string? Epci { get; set; }
    public bool? EstSiege { get; set; }
    public string? EtatAdministratif { get; set; }
    public string? GeoId { get; set; }
    public string? Latitude { get; set; }
    public string? LibelleCommune { get; set; }
    //public List<string>? ListeEnseignes { get; set; }
    //public List<string>? ListeFiness { get; set; }
    //public List<string>? ListeIdBio { get; set; }
    //public List<string>? ListeIdcc { get; set; }
    //public List<string>? ListeIdOrganismeFormation { get; set; }
    //public List<string>? ListeRge { get; set; }
    //public List<string>? ListeUai { get; set; }
    public string? Longitude { get; set; }
    public object? NomCommercial { get; set; }
    public string? Region { get; set; }
    public string? Siret { get; set; }
    public string? StatutDiffusionEtablissement { get; set; }
    public string? TrancheEffectifSalarie { get; set; }
}