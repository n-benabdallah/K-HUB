namespace Hkn.Domain.Modules.Transactions.Entities;

public class LotPrelevementsEntity
{
    public Guid Id { get; set;  }
    public List<Guid> Transactions { get; set; } = [];
    public DateTimeOffset DateTransfert { get; set; }
}
