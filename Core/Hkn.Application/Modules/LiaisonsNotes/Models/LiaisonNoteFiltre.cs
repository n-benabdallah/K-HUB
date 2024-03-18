using Hkn.Application.Modules.LiaisonsNotes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;

namespace Hkn.Application.Modules.LiaisonsNotes.Models;
public class LiaisonNoteFiltre
{
    public Guid? UtilisateurId { get; set; }
    public LiaisonNoteCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public NoteFiltre? NoteFiltre { get; set; }
}
