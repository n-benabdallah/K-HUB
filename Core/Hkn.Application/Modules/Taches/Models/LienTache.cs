using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Taches.Models;
public class LienTache : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienTacheModule Module { get; set; }
    public LienTacheCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Tache? Tache { get; set; }
    public List<LienNote>? LiensNotes { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
    public Guid? SuppressionToken { get; set; } = null;

    // IAuditableUser
    public Guid CreationUserId { get; set; }
    public Guid ModificationUserId { get; set; }
    public Guid? SuppressionUserId { get; set; }
}
