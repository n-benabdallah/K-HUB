using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Transactions.Models;

public class CBInfos : IBornable
{
    public Guid Id { get; set; }
    public required string Alias { get; set; }
    public required string Pan { get; set; }

    // IBornable
    public bool EstActif { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}