using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionRibEntity: ICoordonneesBancairesEntity, IAuditableEntity
{
    public Guid Id { get; set; }
    public CoordonneesBancairesTypeEnum Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}