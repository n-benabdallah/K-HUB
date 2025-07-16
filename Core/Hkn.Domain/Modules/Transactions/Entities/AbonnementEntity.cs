using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Enums;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class AbonnementEntity : IBornableEntity
{
    public Guid Id { get; set; }
    public float MontantInitial { get; set; }
    public float MontantRecurrent { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
    public AbonnementFrequenceEnum Frequence { get; set; }
    public int PrelevementJour { get; set; } // max = 28?
    public Guid? CBInfosId { get; set; }

    // BornableEntity
    public bool EstActif { get; set; } = true;

    public virtual CBInfosEntity? CBInfos { get; set; }
    public virtual ICollection<TransactionPrelevementCBEntity>? Transactions { get; set; }
}
