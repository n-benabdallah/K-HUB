using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;

namespace Hkn.Application.Modules.Transactions.Models;

public class Transaction : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public TransactionStatut Statut { get; set; }
    public TransactionType Type { get; set; }
    public TransactionMode Mode { get; set; }
    public float Montant { get; set; }
    // Devise format ?
    public string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset DateTransaction { get; set; }



    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;


    // IAuditableUserEntity
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
