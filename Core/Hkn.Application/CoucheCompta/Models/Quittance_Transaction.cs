namespace Hkn.Application.CoucheCompta.Models;

public class Quittance_Transaction
{
    public Guid Id { get; set; }
    public Guid? QuittanceId { get; set; }
    public Guid TransactionId { get; set; }
    public Guid DossierId { get; set; }
    public float Montant { get; set; }
    public DateTimeOffset? AffectationDate { get; set; }

    //public virtual Quittance? Quittance { get; set; }
    //public virtual Transaction? Transaction { get; set; }
}