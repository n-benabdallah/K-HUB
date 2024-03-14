using Hkn.Domain.Application.LiaisonsTaches.Enums;

namespace Hkn.Domain.Application.LiaisonsTaches.Entities;
public class LiaisonTacheEntity
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonTacheExterneSystemeEnum ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
}
