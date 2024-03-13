using Hkn.Application.Application.LiaisonsNotes.Enums;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNotes
{
    public Guid Id { get; set; }
    public Guid ExterneSystemeId { get; set; }
    public ExterneSysteme ExterneSysteme { get; set; }
    public Guid UtilisateurId { get; set; }
    public CoucheMetier CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
}
