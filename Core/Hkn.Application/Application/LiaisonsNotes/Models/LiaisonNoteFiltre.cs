using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNoteFiltre 
{
    //public Guid? Id { get; set; }
    //public Guid? ExterneId { get; set; }
    public Guid? UtilisateurId { get; set; }
    public LiaisonNoteCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public NoteFiltre? NoteFiltre { get; set; }
}
