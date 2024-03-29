using Hkn.Application.Modules.Relances.Enums;

namespace Hkn.Application.Modules.Relances.Models;
public class LienRelanceFiltre
{
    public LienRelanceCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public RelanceFiltre? RelanceFiltre { get; set; }
}
