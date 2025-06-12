namespace Hkn.Application.Modules.Transactions.Models;

public class LotVirements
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
