using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Transactions.Models;

public class LotPrelevements : IAuditable
{
    public Guid Id { get; set; }
    public DateTimeOffset TransfertDate { get; set; }
    public int NombreTransactions { get; set; }
    public float SommeTotale { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;
}