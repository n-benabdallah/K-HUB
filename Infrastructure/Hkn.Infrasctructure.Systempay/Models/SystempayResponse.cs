namespace Hkn.Infrasctructure.Systempay.Models;

public class SystempayResponse
{
    public const string StatusSuccess = "SUCCESS";
    public const string StatusError = "ERROR";

    public required string Status { get; set; }
    public required SystempayAnswer Answer { get; set; }
}
