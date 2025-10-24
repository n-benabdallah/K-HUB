using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;

namespace Hkn.Application.Modules.Transactions.Models;

public class Transaction : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public TransactionStatut Statut { get; set; }
    public TransactionType Type { get; set; }
    public TransactionMode Mode { get; set; }
    public float Montant { get; set; }
    public TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public required string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    public string? MetaData { get; set; }
    public Guid DossierId { get; set; }
    public virtual ICollection<Quittance_Transaction>? LiensQuittances { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}