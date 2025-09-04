using Hkn.Domain.Modules.Transactions.Entities;

namespace Hkn.Domain.Application.CoucheCompta.Entities;

public class QuittanceEntity_TransactionEntity
{
    public Guid Id { get; set; }
    public Guid? QuittanceId { get; set; }
    public Guid TransactionId { get; set; }
    public Guid DossierId { get; set; }
    public float Montant { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }

    public virtual QuittanceEntity? Quittance { get; set; }
    public virtual TransactionEntity? Transaction { get; set; }
}