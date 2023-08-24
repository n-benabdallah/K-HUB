using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Presentation.DTOs.Modules.Taches;

public class ProcedureDTO
{
    public Guid Id { get; set; }

    public required TacheType RelatedTacheType { get; set; }

    public TacheStatut Statut { get; set; } = TacheStatut.Brouillon;

    public string? PointClefs { get; set; }

    public required string Titre { get; set; }

    public required string Synopsis { get; set; }

    public required string Corpus { get; set; }

    /**
     * IAuditable
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }
}
