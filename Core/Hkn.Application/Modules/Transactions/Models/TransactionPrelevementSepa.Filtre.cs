namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementSepaFiltre : TransactionFiltre
{
    public DateTimeOffset? DateTransfertDebut { get; set; }
    public DateTimeOffset? DateTransfertFin { get; set; }
    public DateTimeOffset? DatePrelevementDebut { get; set; }
    public DateTimeOffset? DatePrelevementFin { get; set; }
    public MandatFiltre? MandatFiltre { get; set; }
}
