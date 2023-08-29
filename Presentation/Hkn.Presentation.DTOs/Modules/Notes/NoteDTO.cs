using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Presentation.DTOs.Modules.Notes;

public class NoteDTO
{
    public Guid Id { get; set; }

    public required Guid Related { get; set; }

    public required NoteStatut Statut { get; set; } = NoteStatut.Brouillon;

    public required NoteCriticite Criticite { get; set; } = NoteCriticite.Information;

    public required NoteVisibilite Visibilite { get; set; }

    public required string RelatedType { get; set; }

    public required string Commentaire { get; set; }

    /**
     * IAuditableEntity
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }
}
