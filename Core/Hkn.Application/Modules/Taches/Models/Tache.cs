using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class Tache
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public required string Titre { get; set; }
    public string? Description { get; set; }
    public TacheStatut Statut { get; set; } = TacheStatut.Brouillon;
    public TacheCriticite Criticite { get; set; } = TacheCriticite.Normal;
    public TacheType Type { get; set; }
    public TacheCategorie Categorie { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
    public DateTimeOffset? DebutTraitementDate { get; set; }
    public DateTimeOffset? FinTraitementDate { get; set; }
}
