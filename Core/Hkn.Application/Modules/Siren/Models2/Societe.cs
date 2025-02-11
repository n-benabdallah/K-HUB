using Hkn.Application.Modules.Siren.Enums;

namespace Hkn.Application.Modules.Siren.Models;
public class Societe
{
    public string? Siren { get; set; }
    public string? Nom { get; set; }
    public int? NombreEtablissements { get; set; }
    public int? NombreEtablissementsOuverts { get; set; }
    public Siege? Siege { get; set; }
    public ActivitePrincipale? ActivitePrincipale { get; set; }
    public CategorieSociete? CategorieSociete { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? FermetureDate { get; set; }
    public List<Dirigeant>? Dirigeants { get; set; }
    public EtatAdministratifEnum? EtatAdministratif { get; set; }
    public NatureJuridique? NatureJuridique { get; set; }
    public EffectifSalarie? EffectifSalarie { get; set; }
    public StatutDiffusionEnum? StatutDiffusion { get; set; }
    public List<FinanceParAnnee>? Finances { get; set; }
}
