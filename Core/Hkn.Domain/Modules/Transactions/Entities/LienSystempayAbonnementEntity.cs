namespace Hkn.Domain.Modules.Transactions.Entities;

public class LienSystempayAbonnementEntity
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string Alias { get; set; }
}
