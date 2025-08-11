using Hkn.Domain.Application.CoucheCompta.Entities;
using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Enums;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionEntity : IAuditableEntity, IAuditableUserEntity
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public TransactionStatutEnum Statut { get; set; }
    public TransactionTypeEnum Type { get; set; }
    public TransactionModeEnum Mode { get; set; }
    public float Montant { get; set; }
    public TransactionDeviseEnum Devise { get; set; } = TransactionDeviseEnum.Euro;
    public string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    //public TransactionRetourEnum Retour { get; set; } // RejetPrelevement ou RetourVirement
    public Guid DossierId { get; set; }

    //public virtual QuittanceEntity? Quittance { get; set; }
    public virtual ICollection<LienQuittance_TransactionEntity>? LiensQuittances { get; set; }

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
