namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionPrelevementSepaFiltre : TransactionFiltre
{
    public DateTimeOffset? DebutTransfertDate { get; set; }
    public DateTimeOffset? FinTransfertDate { get; set; }
    public DateTimeOffset? DebutPrelevementDate { get; set; }
    public DateTimeOffset? FinPrelevementDate { get; set; }
    public MandatFiltre? MandatFiltre { get; set; }
}
