using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Modules.Notes.Models;

public class NoteFiltre : IAuditableFiltre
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
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionToken { get; set; }
}
