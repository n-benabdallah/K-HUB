using Hkn.Domain.Common.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class TransactionRibEntity: ICoordonneesBancairesEntity
{
    public Guid Id { get; set; }
    public CoordonneesBancairesTypeEnum Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }
}
