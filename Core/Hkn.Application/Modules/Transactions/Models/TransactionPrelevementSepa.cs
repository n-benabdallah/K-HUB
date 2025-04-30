namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementSepa : Transaction
{
    public Guid MandatId { get; set; }
    public DateTimeOffset? DateTransfert { get; set; }
    public DateTimeOffset? DatePrelevement { get; set; }
}
