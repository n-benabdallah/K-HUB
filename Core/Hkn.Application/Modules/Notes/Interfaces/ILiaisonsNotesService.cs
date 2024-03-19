using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface ILiaisonsNotesService
{
    Task<LiaisonNote> CreateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
    Task<LiaisonNote> GetLiaisonNoteIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LiaisonNote>> FilterLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<LiaisonNote> UpdateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
    List<LiaisonNote> FiltrerLiaisonsAvecNotes(List<LiaisonNote> liaisons, NoteFiltre? filtre, CancellationToken cancellationToken = default);
    List<LiaisonNote> GetLiaisonsNotesCoucheMetier(Guid idCoucheMetier, LiaisonNoteCoucheMetier coucheMetier, CancellationToken cancellationToken = default);
}
