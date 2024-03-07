using Hkn.Domain.Common;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Domain.Modules.Notes.Entities;
public class NoteEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public NoteStatutEnum Statut { get; set; } = NoteStatutEnum.Brouillon;
    public NoteCriticiteEnum Criticite { get; set; } = NoteCriticiteEnum.Normal;
    public NoteVisibiliteEnum Visibilite { get; set; } = NoteVisibiliteEnum.General;
    public string? Commentaire { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? ModificationDate { get; set; }

    // ISupprimableEntity
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
