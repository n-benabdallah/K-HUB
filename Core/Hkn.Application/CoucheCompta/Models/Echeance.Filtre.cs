using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Models;

public class EcheanceFiltre
{
    public Guid? DossierId { get; set; }
    public EcheanceStatut? Statut { get; set; }
    public EcheanceType? Type { get; set; }
    public EcheanceNature? Nature { get; set; }
    public float? MontantTotal { get; set; }
    public float? RestantDu { get; set; }
    public DateTimeOffset? IntervalleDebutDebutDate { get; set; }
    public DateTimeOffset? IntervalleFinDebutDate { get; set; }
    public DateTimeOffset? IntervalleDebutFinDate { get; set; }
    public DateTimeOffset? IntervalleFinFinDate { get; set; }
    public DateTimeOffset? IntervalleDebutMEDDate { get; set; }
    public DateTimeOffset? IntervalleFinMEDDate { get; set; }
    public DateTimeOffset? IntervalleDebutSUSPDate { get; set; }
    public DateTimeOffset? IntervalleFinSUSPDate { get; set; }
    public DateTimeOffset? IntervalleDebutRNPPDate { get; set; }
    public DateTimeOffset? IntervalleFinRNPPDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
}
