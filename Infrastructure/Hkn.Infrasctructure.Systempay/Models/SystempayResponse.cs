namespace Hkn.Infrasctructure.Systempay.Models;

public class SystempayResponse
{
    public const string StatusSuccess = "SUCCESS";
    public const string StatusError = "ERROR";

    public string Status { get; set; }
    public PaymentOrder Answer { get; set; }
    //public SysAnswer Answer { get; set; }
}
