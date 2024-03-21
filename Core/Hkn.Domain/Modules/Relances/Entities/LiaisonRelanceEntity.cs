using Hkn.Domain.Common;
using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Modules.Relances.Entities;
public class LiaisonRelanceEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonRelanceExterneSystemeEnum ExterneSysteme { get; set; }
    public LiaisonRelanceCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
