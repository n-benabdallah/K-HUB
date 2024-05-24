using Hkn.Application.Modules.Notes.Enums;

namespace Hkn.Application.Modules.Notes.Models;
public class LienNoteFiltre
{
    public Guid? CreateurId { get; set; }
    public LienNoteCoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
    public Guid? SuppressionToken { get; set; }
    public NoteFiltre? NoteFiltre { get; set; }
}
