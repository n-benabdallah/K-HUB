using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class LienNote : IAuditable, IAuditableUser
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public LienNoteModule Module { get; set; }
    public LienNoteCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Note? Note { get; set; }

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
