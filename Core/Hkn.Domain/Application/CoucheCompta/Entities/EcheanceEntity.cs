using Hkn.Domain.Application.CoucheCompta.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Domain.Application.CoucheCompta.Entities;

public class EcheanceEntity : IAuditableEntity, IBornableEntity
{
    public Guid Id { get; set; }
    public Guid DossierId { get; set; }
    public EcheanceStatutEnum Statut { get; set; }
    public DateTimeOffset StatutDate { get; set; }
    public EcheanceTypeEnum Type { get; set; }
    public EcheanceNatureEnum Nature { get; set; }
    public float MontantTotal { get; set; }
    public float RestantDu { get; set; }
    public DateTimeOffset? MEDDate { get; set; }
    public DateTimeOffset? SUSPDate { get; set; }
    public DateTimeOffset? RNPPDate { get; set; }

    // IAuditableEntity
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IBornableEntity
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
