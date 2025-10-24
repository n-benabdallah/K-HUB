namespace Hkn.Infrastructure.XmlSepaGenerator.Models;

public class GroupHeader
{
    public required string MessageId { get; set; } // // Identifiant unique du fichier
    public DateTime CreationDateTime { get; set; } // Date/heure de création
    public required string InitiatingPartyName { get; set; } // Nom du créancier 
}
