namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class GroupHeader
{
    public string MessageId { get; set; }
    public DateTime CreationDateTime { get; set; }
    public string InitiatingPartyName { get; set; }
}
