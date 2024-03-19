using Hkn.Domain.Common;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Domain.Modules.Notes.Entities;
public class LiaisonNoteEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonNoteExterneSystemeEnum ExterneSysteme { get; set; }
    public Guid CreateurId { get; set; }
    public LiaisonNoteCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
