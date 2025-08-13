using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Models;

public class Quittance : IAuditable
{
    public Guid Id { get; set; }
    public Guid ContratId { get; set; }
    public QuittanceStatut Statut { get; set; }
    public DateTimeOffset StatutDate { get; set; }
    public QuittanceType Type { get; set; }
    public QuittanceNature Nature { get; set; }
    public float ClientSommeTTC { get; set; }
    public Guid EcheanceId { get; set; }

    //public virtual Echeance? Echeance { get; set; }
    //public virtual ICollection<LienQuittance_Transaction>? LiensTransactions { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;
}