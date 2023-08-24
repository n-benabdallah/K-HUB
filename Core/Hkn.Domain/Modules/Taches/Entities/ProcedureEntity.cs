using Hkn.Domain.Common;
using Hkn.Domain.Modules.Taches.Enums;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Domain.Modules.Taches.Entities;

public class ProcedureEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required TacheTypeEnum RelatedTacheType { get; set; }

    public TacheStatutEnum Statut { get; set; } = TacheStatutEnum.Brouillon;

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
    [DataType(DataType.MultilineText)]
    [MinLength(2)]
    public required string Corpus { get; set; }

    /**
     * IAuditableEntity
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    /**
     * ISupprimableEntity
     */
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
