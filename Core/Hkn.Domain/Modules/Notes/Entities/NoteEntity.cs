using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Domain.Modules.Notes.Entities;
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
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;
}
