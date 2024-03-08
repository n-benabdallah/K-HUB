using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class Note
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public NoteStatut Statut { get; set; } = NoteStatut.Brouillon;
    public NoteCriticite Criticite { get; set; } = NoteCriticite.Normal;
    public NoteVisibilite Visibilite { get; set; }
    public string? Commentaire { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
}
