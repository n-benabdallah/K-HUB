using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LienRelance : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienRelanceModule Module { get; set; }
    public LienRelanceCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Relance? Relance { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
