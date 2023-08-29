using Hkn.Domain.Common;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Domain.Modules.Notes.Entities;

public class NoteEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required Guid Related { get; set; }

    public required NoteStatutEnum Statut { get; set; } = NoteStatutEnum.Brouillon;

    public required NoteCriticiteEnum Criticite { get; set; } = NoteCriticiteEnum.Information;

    public required NoteVisibiliteEnum Visibilite { get; set; }

    public required string RelatedType { get; set; }

    public required string Commentaire { get; set; }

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
