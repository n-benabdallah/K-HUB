using Hkn.Domain.Application.LienRelances.Enums;
using Hkn.Domain.Common;

namespace Hkn.Domain.Application.LienRelances.Entities;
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
