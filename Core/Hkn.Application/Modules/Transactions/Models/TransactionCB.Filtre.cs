namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionCBFiltre : TransactionFiltre
{
    public DateTimeOffset? DateExpirationDebut { get; set; }
    public DateTimeOffset? DateExpirationFin { get; set; }
}
