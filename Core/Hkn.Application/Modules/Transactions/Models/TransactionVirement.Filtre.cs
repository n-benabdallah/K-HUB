using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionVirementFiltre : TransactionFiltre
{
    [BindNever]
    public Guid? ClientRibId { get; set; }
    public DateTimeOffset? DebutTransfertDate { get; set; }
    public DateTimeOffset? FinTransfertDate { get; set; }
    public DateTimeOffset? DebutVirementDate { get; set; }
    public DateTimeOffset? FinVirementDate { get; set; }
}
