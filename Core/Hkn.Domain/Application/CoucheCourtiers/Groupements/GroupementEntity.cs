using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCourtiers.Groupements;
public class GroupementEntity : IAuditableEntity, IAuditableUserEntity
{
    public required Guid Id { get; set; }
    public required string Libelle { get; set; }

    public virtual List<GroupementEntity_AgenceEntity>? Agences { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public required Guid CreationUserId { get; set; }
    public required Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
