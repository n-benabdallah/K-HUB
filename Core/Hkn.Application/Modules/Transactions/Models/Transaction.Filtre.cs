using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public TransactionStatut? Statut { get; set; }
    public TransactionType? Type { get; set; }
    public TransactionMode? Mode { get; set; }
    public float? Montant { get; set; }
    public TransactionDevise? Devise { get; set; } = TransactionDevise.Euro;
    public string? Libelle { get; set; }
    public Guid? HokenRibId { get; set; }
    public DateTimeOffset? DebutTransactionDate { get; set; }
    public DateTimeOffset? FinTransactionDate { get; set; }

    public bool? InclureSupprime { get; set; } = false;
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? CreationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? SuppressionDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public DateTimeOffset? ModificationDate { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionToken { get; set; }
    
    [SwaggerSchema(ReadOnly = true)]
    public Guid? CreationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? ModificationUserId { get; set; }
    [SwaggerSchema(ReadOnly = true)]
    public Guid? SuppressionUserId { get; set; }
}
