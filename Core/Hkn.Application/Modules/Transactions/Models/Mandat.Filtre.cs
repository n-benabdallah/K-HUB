namespace Hkn.Application.Modules.Transactions.Models;

public class MandatFiltre
{
    public Guid? Id { get; set; }
    public string? RumId { get; set; }
    public string? ICS { get; set; }
    public Guid? DossierId { get; set; }
    public Guid? HokenRibId { get; set; }
    public Guid? ClientRibId { get; set; }
    public DateTimeOffset? DebutDernierPrelevementDate { get; set; }
    public DateTimeOffset? FinDernierPrelevementDate { get; set; }
    public bool? EstActif { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public bool? InclureSupprime { get; set; }
    public bool? FirstPrelevement { get; set; }
}
