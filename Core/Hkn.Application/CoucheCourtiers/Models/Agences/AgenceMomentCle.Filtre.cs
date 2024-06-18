using Hkn.Application.CoucheCourtiers.Enums;

namespace Hkn.Application.CoucheCourtiers.Models.Agences;
public class AgenceMomentCleFiltre
{
    public Guid? AgenceId { get; set; }
    public AgenceEvenement? Moment { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
