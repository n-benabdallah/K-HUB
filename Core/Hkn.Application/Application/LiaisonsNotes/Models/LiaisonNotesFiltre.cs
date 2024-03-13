using Hkn.Application.Application.LiaisonsNotes.Enums;

namespace Hkn.Application.Application.LiaisonsNotes.Models;
public class LiaisonNotesFiltre 
{
    //public Guid? Id { get; set; }
    //public Guid? ExterneId { get; set; }
    public Guid? UtilisateurId { get; set; }
    public CoucheMetier? CoucheMetier { get; set; }
    public Guid? CoucheMetierId { get; set; }
}
