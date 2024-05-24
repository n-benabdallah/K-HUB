using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class LienTacheFiltre
{
    public Guid? CreateurId { get; set; }
    public LienTacheCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public TacheFiltre? TacheFiltre { get; set; }
}
