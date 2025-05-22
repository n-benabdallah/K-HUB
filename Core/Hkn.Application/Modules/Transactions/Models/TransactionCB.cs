namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionCB : Transaction
{
    public DateTimeOffset ExpirationLienDate { get; set; }
}
