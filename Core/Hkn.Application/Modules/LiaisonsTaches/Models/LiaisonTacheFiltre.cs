using Hkn.Application.Modules.LiaisonsTaches.Enums;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;

namespace Hkn.Application.Modules.LiaisonsTaches.Models;
public class LiaisonTacheFiltre
{
    public Guid? UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public TacheFiltre? TacheFiltre { get; set; }
}
