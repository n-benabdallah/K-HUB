using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class LienTache : IAuditable
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienTacheModule Module { get; set; }
    // TODO : à mettre dans IAuditableUser
    public Guid CreateurId { get; set; }
    public LienTacheCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Tache? Tache { get; set; }
    public List<LienNote>? LiensNotes { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
