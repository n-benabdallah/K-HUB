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
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUserEntity
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid SuppressionUserId { get; set; }
}
