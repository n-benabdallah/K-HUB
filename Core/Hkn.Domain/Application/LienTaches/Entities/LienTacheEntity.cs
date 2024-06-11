using Hkn.Domain.Application.LienTaches.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.LienTaches.Entities;
public class LienTacheEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienTacheModuleEnum Module { get; set; }
    public LienTacheCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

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
