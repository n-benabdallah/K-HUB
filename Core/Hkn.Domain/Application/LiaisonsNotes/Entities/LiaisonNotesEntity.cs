using Hkn.Domain.Application.LiaisonsNotes.Enums;

namespace Hkn.Domain.Application.LiaisonsNotes.Entities;
public class LiaisonNotesEntity
{
    public Guid Id { get; set; }
    public Guid ExterneId { get; set; }
    public Guid UtilisateurId { get; set; }
    public CoucheMetierEnum CoucheMetier { get; set; }
    public Guid CoucheMetierId { get; set; }
}
