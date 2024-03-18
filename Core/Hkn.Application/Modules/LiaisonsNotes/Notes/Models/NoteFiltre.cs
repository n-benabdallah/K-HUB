using Hkn.Application.Modules.LiaisonsNotes.Notes.Enums;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
public class NoteFiltre
{
    public NoteStatut? Statut { get; set; }
    public NoteCriticite? Criticite { get; set; }
    public NoteVisibilite? Visibilite { get; set; }
    public string? Commentaire { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public DateTimeOffset? IntervalleDateDebut { get; set; }
    public DateTimeOffset? IntervalleDateFin { get; set; }
}
