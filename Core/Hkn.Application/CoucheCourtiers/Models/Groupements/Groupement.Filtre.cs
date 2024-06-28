using Hkn.Application.CoucheCourtiers.Models.Agences;

namespace Hkn.Application.CoucheCourtiers.Models.Groupements;
public class GroupementFiltre
{
    public string? Libelle { get; set; }
    public AgenceFiltre? AgenceFiltre { get; set; }
    public DateTimeOffset? CreationDate { get; set; }
    public bool? InclureSupprime { get; set; }
    public Guid? SuppressionToken { get; set; }
    public Guid? CreationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
