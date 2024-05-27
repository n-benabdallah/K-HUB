using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Models;
public class AgenceMomentCleFiltre
{
    public Guid? AgenceId { get; set; }
    public MomentCle? Moment { get; set; }
    public DateTimeOffset? DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }
}
