using Hkn.Domain.Application.CoucheCompta.Enums;
using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;

namespace Hkn.Domain.Application.CoucheCompta.Entities;

public class QuittanceEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ContratId { get; set; }
    public QuittanceStatutEnum Statut { get; set; }
    public DateTimeOffset StatutDate { get; set; }
    public QuittanceTypeEnum Type { get; set; }
    public QuittanceNatureEnum Nature { get; set; }
    public float ClientSommeTTC { get; set; }
    public virtual ICollection<TransactionEntity>? Transactions { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;
}
