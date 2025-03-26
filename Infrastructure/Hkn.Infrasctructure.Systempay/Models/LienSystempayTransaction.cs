namespace Hkn.Infrasctructure.Systempay.Model;

public class LienSystempayTransaction
{
    public required Guid ModuleId { get; set; }
    public required string SystempayId { get; set; }
    public required string LienTransaction { get; set; }
}
