namespace Hkn.Application.CoucheCompta.Models;

public class Quittance_TransactionFiltre
{
    public Guid? QuittanceId { get; set; }
    public Guid? TransactionId { get; set; }
    public Guid? DossierId { get; set; }
    public float? Montant { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }
}