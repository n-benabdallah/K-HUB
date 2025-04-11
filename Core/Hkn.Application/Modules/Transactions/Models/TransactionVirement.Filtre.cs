using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionVirementFiltre : TransactionFiltre
{
    [BindNever]
    public Guid? ClientRibId { get; set; }
    public DateTimeOffset? DateTransfertDebut { get; set; }
    public DateTimeOffset? DateTransfertFin { get; set; }
    public DateTimeOffset? DateVirementDebut { get; set; }
    public DateTimeOffset? DateVirementFin { get; set; }
}
