using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class CBInfosEntity : IBornableEntity
{
    public Guid Id { get; set; }
    public required string Alias { get; set; }
    public required string Pan { get; set; }

    // IBornableEntity
    public bool EstActif { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }

    public virtual ICollection<AbonnementEntity>? Abonnements { get; set; }
}