using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Taches.Enums;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Application.Modules.Taches.Models;

public class Procedure : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

    public required TacheType RelatedTacheType { get; set; }

    public TacheStatut Statut { get; set; } = TacheStatut.Brouillon;

    public string? PointClefs { get; set; }

    [Required]
    [MaxLength(512)]
    [MinLength(2)]
    public required string Titre { get; set; }

    [Required]
    [MaxLength(4096)]
    [MinLength(2)]
    public required string Synopsis { get; set; }

    [Required]
    [MinLength(2)]
    public required string Corpus { get; set; }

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
