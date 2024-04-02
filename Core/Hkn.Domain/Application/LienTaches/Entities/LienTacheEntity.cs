using Hkn.Domain.Application.LienTaches.Enums;
using Hkn.Domain.Common;

namespace Hkn.Domain.Application.LienTaches.Entities;
public class LienTacheEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienTacheModuleEnum Module { get; set; }
    // TODO : création interface IAuditableUserEntity
    public Guid CreateurId { get; set; }
    public LienTacheCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
