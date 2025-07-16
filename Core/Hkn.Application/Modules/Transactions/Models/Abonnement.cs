using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;

namespace Hkn.Application.Modules.Transactions.Models;

public class Abonnement : IBornable
{
    public Guid Id { get; set; }
    public float MontantInitial { get; set; }
    public float MontantRecurrent { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
    public AbonnementFrequence Frequence { get; set; }
    public int PrelevementJour { get; set; }
    public Guid? CBInfosId { get; set; }

    // Bornable
    public bool EstActif { get; set; } = true;
}