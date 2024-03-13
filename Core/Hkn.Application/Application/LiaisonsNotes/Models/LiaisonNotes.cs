using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNotes
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public string? ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public CoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
}
