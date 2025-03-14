namespace Hkn.Infrasctructure.Systempay.Models;

public class SmsDetails
{
    public string? PhoneNumber { get; set; } // Numéro de téléphone sur lequel envoyer le SMS.
    public string? Message { get; set; } // Message SMS à envoyer.
}
