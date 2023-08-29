using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;

public class Note : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

    public required Guid Related { get; set; }

    public required NoteStatut Statut { get; set; } = NoteStatut.Brouillon;

    public required NoteCriticite Criticite { get; set; } = NoteCriticite.Information;

    public required NoteVisibilite Visibilite { get; set; }

    public required string RelatedType { get; set; }

    public required string Commentaire { get; set; }

    /**
     * IAuditable
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    /**
     * ISupprimable
     */
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
