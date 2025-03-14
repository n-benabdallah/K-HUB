namespace Hkn.Infrasctructure.Systempay.Models;

public class MailDetails
{
    public string? Subject { get; set; } // Permet de personnaliser l'objet de l'e-mail
    public string? Body { get; set; } // Corps de l'e-mail 
    public string? Recipient { get; set; } // Destinataire de l'e-mail.
    public string? Bcc { get; set; } // Liste des destinataires supplémentaires de l'ordre de paiement. Ces destinataires ne sont pas visibles par le destinataire principal (recipient).
}
 