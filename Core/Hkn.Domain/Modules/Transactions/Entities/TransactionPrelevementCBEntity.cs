namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionPrelevementCBEntity : TransactionEntity
{
    public DateTimeOffset? PrelevementDate { get; set; }
    public Guid? AbonnementId { get; set; }

    public virtual AbonnementEntity? Abonnement { get; set; }
}