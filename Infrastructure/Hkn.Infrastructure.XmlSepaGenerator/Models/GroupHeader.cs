namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class GroupHeader
{
    public string MessageId { get; set; } // // Identifiant unique du fichier
    public DateTime CreationDateTime { get; set; } // Date/heure de création
    public string InitiatingPartyName { get; set; } // Nom du créancier 
}
