using Hkn.Domain.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class Tache
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public TacheStatutEnum Statut { get; set; } = TacheStatutEnum.Brouillon;
    public TacheCriticiteEnum Criticite { get; set; } = TacheCriticiteEnum.Normal;
    public TacheTypeEnum Type { get; set; }
    public TacheCategorieEnum Categorie { get; set; }
    public string Titre { get; set; } = "Titre";
    public string? Description { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
    public DateTimeOffset? DebutTraitemntDate { get; set; }
    public DateTimeOffset? FinTraitementDate { get; set; }
}
