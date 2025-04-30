namespace Hkn.Application.Modules.Transactions.Models;

public class LotPrelevements
{
    public Guid Id { get; set; }
    public List<Guid> Transactions { get; set; } = [];
    public DateTimeOffset DateTransfert { get; set; }
}