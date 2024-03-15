using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Interfaces;
public interface ILiaisonsNotesService
{
    Task<LiaisonNote> CreateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
    Task<LiaisonNote> GetLiaisonNoteIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LiaisonNote>> FilterLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<LiaisonNote> UpdateLiaisonNoteAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
    List<LiaisonNote> FiltrerLiaisonsAvecNotes(List<LiaisonNote> liaisons, NoteFiltre? filtre, CancellationToken cancellationToken = default);
    List<LiaisonNote> GetLiaisonsNotesCoucheMetier(Guid idCoucheMetier, LiaisonNoteCoucheMetier coucheMetier, CancellationToken cancellationToken = default);
}
