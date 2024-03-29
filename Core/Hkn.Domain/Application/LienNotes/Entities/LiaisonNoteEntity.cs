using Hkn.Domain.Application.LienNotes.Enums;
using Hkn.Domain.Common;

namespace Hkn.Domain.Application.LienNotes.Entities;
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
