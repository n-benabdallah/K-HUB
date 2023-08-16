using Hkn.Domain.Common;
using Hkn.Domain.Enums;
using Hkn.Domain.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hkn.Domain.Notes;

public class NoteEntity : ISoftDeletableEntity
{
    [Key]
    public Guid Id { get; set; }

    public StatusEnum Statut { get; set; } = StatusEnum.Draft;

    public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

    [Required]
    public required AccessLevelEnum AccessLevel { get; set; }

    [Required]
    public required Guid Related { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(20)]
    public required string Category { get; set; }

    [Required]
    public required string Text { get; set; }

    [Required]
    [ForeignKey(nameof(CreatedBy))]
    public required Guid CreatedById { get; set; }

    public UserEntity? CreatedBy { get; set; }

    [Required]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; } = false;
    
    public DateTimeOffset? DeletedAt { get; set; }
}
