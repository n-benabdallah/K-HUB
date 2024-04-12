namespace Hkn.Application.Modules.Siren.Models;
public class Societe
{
    public string? Siren { get; set; }
    public string? Nom { get; set; }
    public int? NombreEtablissements { get; set; }
    public int? NombreEtablissementsOuverts { get; set; }
    public Siege? Siege { get; set; }
    public ActivitePrincipale? ActivitePrincipale { get; set; }
    public string? CategorieEntreprise { get; set; }
    public string? AnneeCategorieEntreprise { get; set; }
    public DateTime? CreationDate { get; set; }
    public DateTime? FermetureDate { get; set; }
    public List<Dirigeant>? Dirigeants { get; set; }
    public string? EtatAdministratif { get; set; }
    public NatureJuridique? NatureJuridique { get; set; }
    public string? TrancheEffectifSalarie { get; set; }
    public string? AnneeTrancheEffectifSalarie { get; set; }
    public string? StatutDiffusion { get; set; }
    //public List<FinanceParAnnee>? Finances { get; set; }
    
}
