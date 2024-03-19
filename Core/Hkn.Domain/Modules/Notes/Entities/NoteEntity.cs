using Hkn.Domain.Common;
using Hkn.Domain.Modules.LiaisonsNotes.Notes.Enums;

namespace Hkn.Domain.Modules.LiaisonsNotes.Notes.Entities;
public class NoteEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public NoteStatutEnum Statut { get; set; } = NoteStatutEnum.Brouillon;
    public NoteCriticiteEnum Criticite { get; set; } = NoteCriticiteEnum.Normal;
    public NoteVisibiliteEnum Visibilite { get; set; } = NoteVisibiliteEnum.General;
    public string? Commentaire { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }

}
