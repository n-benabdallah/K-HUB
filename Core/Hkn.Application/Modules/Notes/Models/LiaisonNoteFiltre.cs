using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class LiaisonNoteFiltre
{
    public Guid? CreateurId { get; set; }
    public LiaisonNoteCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public NoteFiltre? NoteFiltre { get; set; }
}
