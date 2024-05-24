using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceCompagnieFiltre : IAuditableFiltre, IAuditableUserFiltre
{
    public string? Libelle { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public DateTimeOffset? ModificationDate { get; set; }
    public bool? InclureSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
    public Guid? SuppressionToken { get; set; }
    public Guid? CreationUserId { get; set; }
    public Guid? ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
    public AgenceFiltre? AgenceFiltre { get; set; }
}
