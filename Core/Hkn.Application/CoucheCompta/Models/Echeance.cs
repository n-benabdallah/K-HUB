using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Models;

public class Echeance : IAuditable, IBornable
{
    public Guid Id { get; set; }
    public Guid DossierId { get; set; }
    public EcheanceStatut Statut { get; set; }
    public DateTimeOffset StatutDate { get; set; }
    public EcheanceType Type { get; set; }
    public EcheanceNature Nature { get; set; }
    public float MontantTotal { get; set; }
    public float RestantDu { get; set; }
    public DateTimeOffset? MEDDate { get; set; }
    public DateTimeOffset? SUSPDate { get; set; }
    public DateTimeOffset? RNPPDate { get; set; }

    // IAuditable
    public required DateTimeOffset CreationDate { get; set; }
    public required DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public required bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IBornable
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
