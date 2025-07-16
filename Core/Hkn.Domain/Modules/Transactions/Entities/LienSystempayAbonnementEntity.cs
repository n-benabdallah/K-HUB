using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class LienSystempayAbonnementEntity : IAuditableEntity
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string Alias { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;
}
