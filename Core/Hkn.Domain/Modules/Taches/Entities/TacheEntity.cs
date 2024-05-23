using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Taches.Enums;

namespace Hkn.Domain.Modules.Taches.Entities;
public class TacheEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    // TODO : revoir nom pour spécifier application ApplicationUserId
    public Guid? PersonneAffecteeId { get; set; } = null;
    public required string Titre { get; set; }
    public string? Description { get; set; }
    public TacheStatutEnum Statut { get; set; } = TacheStatutEnum.Brouillon;
    public TacheCriticiteEnum Criticite { get; set; } = TacheCriticiteEnum.Normal;
    public TacheTypeEnum Type { get; set; }
    public TacheCategorieEnum Categorie { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
    public DateTimeOffset? DebutTraitementDate { get; set; }
    public DateTimeOffset? FinTraitementDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;
}
