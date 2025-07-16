using Hkn.Application.Common.Interfaces;

namespace Hkn.Module.Transactions.Models;

public class LienSystempayAbonnement : IAuditable
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string Alias { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; } = null;
}
