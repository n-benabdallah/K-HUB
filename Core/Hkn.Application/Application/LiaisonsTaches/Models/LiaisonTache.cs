using Hkn.Application.Application.LiaisonsTaches.Enums;

namespace Hkn.Application.Application.LiaisonsTaches.Models;
internal class LiaisonTache
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonTacheExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
}
