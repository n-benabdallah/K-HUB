using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Transactions.Models;

public class Mandat : IBornable, IAuditable
{
    public Guid Id { get; set; }
    public required string RumId { get; set; }
    public required string ICS { get; set; } // Identifiant creancier
    public Guid DossierId { get; set; }
    public Guid HokenRibId { get; set; }
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? DernierPrelevementDate { get; set; }

    // IBornable
    public bool EstActif { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}