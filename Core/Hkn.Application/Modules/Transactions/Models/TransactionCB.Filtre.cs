namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionCBFiltre : TransactionFiltre
{
    public DateTimeOffset? DebutExpirationDate { get; set; }
    public DateTimeOffset? FinExpirationDate { get; set; }
}
