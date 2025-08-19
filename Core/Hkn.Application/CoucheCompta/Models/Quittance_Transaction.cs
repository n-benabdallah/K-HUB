using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.CoucheCompta.Models;

public class Quittance_Transaction
{
    public Guid QuittanceId { get; set; }
    public Guid TransactionId { get; set; }

    public virtual Quittance? Quittance { get; set; }
    public virtual Transaction? Transaction { get; set; }
}
