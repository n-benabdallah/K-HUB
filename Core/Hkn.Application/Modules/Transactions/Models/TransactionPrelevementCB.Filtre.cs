namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementCBFiltre : TransactionFiltre
{
    public DateTimeOffset? DatePrelevementDebut { get; set; }
    public DateTimeOffset? DatePrelevementFin { get; set; }
}
