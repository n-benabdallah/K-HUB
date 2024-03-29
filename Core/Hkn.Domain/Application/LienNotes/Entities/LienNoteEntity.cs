using Hkn.Domain.Application.LienNotes.Enums;
using Hkn.Domain.Common;

namespace Hkn.Domain.Application.LienNotes.Entities;
public class LienNoteEntity : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienNoteModuleEnum Module { get; set; }
    public Guid CreateurId { get; set; }
    public LienNoteCoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }

    // IAuditableEntity
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
