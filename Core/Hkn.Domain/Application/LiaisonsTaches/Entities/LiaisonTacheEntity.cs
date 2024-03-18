using Hkn.Domain.Application.LiaisonsTaches.Enums;
using Hkn.Domain.Common;

namespace Hkn.Domain.Application.LiaisonsTaches.Entities;
public class LiaisonTacheEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonTacheExterneSystemeEnum ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonTacheCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
