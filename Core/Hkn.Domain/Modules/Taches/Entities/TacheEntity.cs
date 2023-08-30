using Hkn.Domain.Common;
using Hkn.Domain.Modules.Taches.Enums;

namespace Hkn.Domain.Modules.Taches.Entities;

public class TacheEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required Guid Related { get; set; }

    public required TacheStatutEnum Statut { get; set; } = TacheStatutEnum.Brouillon;

    public required TacheCriticiteEnum Criticite { get; set; } = TacheCriticiteEnum.Information;

    public required TacheVisibiliteEnum Visibilite { get; set; }

    public required TacheTypeEnum Type { get; set; }

    public required string RelatedType { get; set; }

    public required string Titre { get; set; }

    public required string Description { get; set; }

    public Guid? AffectationMembreId { get; set; }

    public MembreEntity? AffectationMembre { get; set; }

    /**
     * IAuditableEntity
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    /**
     * ISupprimableEntity
     */
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
