using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Transactions.Models;

public class TransactionRib : ICoordonneesBancaires
{
    public Guid Id { get; set; }
    public CoordonneesBancairesType Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }
}
