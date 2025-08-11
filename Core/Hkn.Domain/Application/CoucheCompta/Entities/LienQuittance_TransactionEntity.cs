using Hkn.Domain.Modules.Transactions.Entities;

namespace Hkn.Domain.Application.CoucheCompta.Entities;

public class LienQuittance_TransactionEntity
{
    public Guid Id { get; set; }
    public Guid QuittanceId { get; set; }
    public Guid TransactionId { get; set; }

    public virtual QuittanceEntity? Quittance { get; set; }
    public virtual TransactionEntity? Transaction { get; set; }
}