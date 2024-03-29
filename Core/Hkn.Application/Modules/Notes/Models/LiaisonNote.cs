using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class LiaisonNote : IAuditable
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonNoteExterneSysteme ExterneSysteme { get; set; }
    // TODO : à mettre dans IAuditableUser
    public Guid CreateurId { get; set; }
    public LiaisonNoteCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Note? Note { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
