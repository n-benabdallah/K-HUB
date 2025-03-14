namespace Hkn.Infrasctructure.Systempay.Models;

public class ChannelDetails
{
    public string? ChannelType { get; set; } // Type de l'ordre de paiement à créer (MAIL/URL/SMS)
    public MailDetails? MailsDetails { get; set; }
    public SmsDetails? SmsDetails { get; set; }
    public UrlDetails? UrlDetails { get; set; }
}
