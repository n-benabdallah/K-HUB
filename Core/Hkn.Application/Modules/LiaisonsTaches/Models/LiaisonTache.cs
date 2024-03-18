using Hkn.Application.Common.Models;
using Hkn.Application.Modules.LiaisonsTaches.Enums;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;

namespace Hkn.Application.Modules.LiaisonsTaches.Models;
public class LiaisonTache : IAuditable
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonTacheExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Tache? Tache { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
