namespace Hkn.Infrasctructure.Systempay.Models;

public class Customer
{
    public string? Reference { get; set; }
    public string? Email { get; set; }
    public BillingDetails? BillingDetails { get; set; }
    public string? IpAddress { get; set; }
}
