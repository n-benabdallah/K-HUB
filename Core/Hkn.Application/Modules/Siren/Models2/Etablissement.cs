using Hkn.Application.Modules.Siren.Enums;

namespace Hkn.Application.Modules.Siren.Models;
public class Etablissement
{
    public ActivitePrincipale? ActivitePrincipale { get; set; }
    public CoordonneesPostales? CoordonneesPostales { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? DebutActiviteDate { get; set; }
    public DateTime? FermetureDate { get; set; }
    public bool? EstSiege { get; set; }
    public EtatAdministratifEnum? EtatAdministratif { get; set; }
    public string? NomCommercial { get; set; }
    public string? Siret { get; set; }
    public StatutDiffusionEnum? StatutDiffusionEtablissement { get; set; }
    public EffectifSalarie? EffectifSalarie { get; set; }
}