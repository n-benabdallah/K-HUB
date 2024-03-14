using Hkn.Application.Application.LiaisonsTaches.Enums;

namespace Hkn.Application.Application.LiaisonsTaches.Models;
public class LiaisonTacheFiltre
{
    public Guid? UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
}
