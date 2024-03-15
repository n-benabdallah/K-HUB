using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNote
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public LiaisonNoteExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public LiaisonNoteCoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
    public Note? Note { get; set; }
}
