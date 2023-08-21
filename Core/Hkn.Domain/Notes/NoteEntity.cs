using Hkn.Domain.Common;
using Hkn.Domain.Enums;
using Hkn.Domain.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hkn.Domain.Notes;

public class NoteEntity : ISoftDeletableEntity
{
    public Guid Id { get; set; }

    public StatusEnum Statut { get; set; } = StatusEnum.Draft;

    public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

    public required AccessLevelEnum AccessLevel { get; set; }

    public required Guid Related { get; set; }

    public required string Category { get; set; }

    public required string Text { get; set; }

    public required Guid CreatedById { get; set; }

    public UserEntity? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; } = false;
    
    public DateTimeOffset? DeletedAt { get; set; }
}
