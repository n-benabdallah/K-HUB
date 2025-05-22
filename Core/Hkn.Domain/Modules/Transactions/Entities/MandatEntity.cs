using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Modules.Transactions.Entities;

public class MandatEntity : IBornableEntity, IAuditableEntity
{
    public Guid Id { get; set; }
    public required string RumId { get; set; }
    public required string ICS { get; set; }
    public Guid DossierId { get; set; }
    public Guid HokenRibId { get; set; }
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? DernierPrelevementDate { get; set; }

    //IBornableEntity
    public bool EstActif { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
}
