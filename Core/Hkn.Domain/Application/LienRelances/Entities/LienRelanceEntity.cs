using Hkn.Domain.Application.LienRelances.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.LienRelances.Entities;
public class LienRelanceEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienRelanceModuleEnum Module { get; set; }
    public LienRelanceCoucheMetierEnum CoucheMetier { get; set; }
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
