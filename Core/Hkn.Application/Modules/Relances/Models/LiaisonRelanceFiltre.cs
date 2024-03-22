using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LiaisonRelanceFiltre
{
    public LiaisonRelanceCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public RelanceFiltre? RelanceFiltre { get; set; }
}
