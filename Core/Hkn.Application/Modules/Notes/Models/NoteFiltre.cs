using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class NoteFiltre
{
    public Guid? Id { get; set; }
    public Guid? ExterneId { get; set; }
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
