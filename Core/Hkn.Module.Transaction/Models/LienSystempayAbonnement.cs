namespace Hkn.Module.Transactions.Models;

public class LienSystempayAbonnement
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string Alias { get; set; }
}
