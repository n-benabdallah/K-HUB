namespace Hkn.Infrasctructure.Systempay.Models;

public class ChannelDetails
{
    public string? ChannelType { get; set; }
    public MailDetails? MailsDetails { get; set; }
    public SmsDetails? SmsDetails { get; set; }
    public UrlDetails? UrlDetails { get; set; }
}
