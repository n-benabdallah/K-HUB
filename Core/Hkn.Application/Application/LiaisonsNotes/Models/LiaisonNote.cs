using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Common.Models;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNote : IAuditable
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonNoteExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonNoteCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Note? Note { get; set; }

    // IAuditable
    public DateTimeOffset CreationDate { get; set; }
    public DateTimeOffset ModificationDate { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
    public bool EstSupprime { get; set; } = false;
}
