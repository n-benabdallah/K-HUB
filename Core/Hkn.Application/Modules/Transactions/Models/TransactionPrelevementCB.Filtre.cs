namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementCBFiltre : TransactionFiltre
{
    public DateTimeOffset? DebutPrelevementDate { get; set; }
    public DateTimeOffset? FinPrelevementDate { get; set; }
}
