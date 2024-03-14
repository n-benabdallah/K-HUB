using Hkn.Application.Application.LiaisonsTaches.Enums;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Application.LiaisonsTaches.Models;
public class LiaisonTache
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonTacheExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Tache? Tache { get; set; }
}
