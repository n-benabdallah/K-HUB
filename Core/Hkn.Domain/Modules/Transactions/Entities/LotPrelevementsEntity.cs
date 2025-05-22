using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class LotPrelevementsEntity : IAuditableEntity
{
    public Guid Id { get; set;  }
    public DateTimeOffset TransfertDate { get; set; }
    public int NombreTransactions { get; set; }
    public float SommeTotale { get; set; }

    public virtual ICollection<TransactionPrelevementSepaEntity>? Transactions { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;
}
