using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface ILiensNotesService
{
    Task<LienNote> CreateLienNoteAsync(LienNote lien, CancellationToken cancellationToken = default);
    Task<LienNote> GetLienNoteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LienNote> DeleteLienNoteAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default); 
    Task<LienNote> RestoreLienNoteAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<List<LienNote>> FilterLiensNotesAsync(LienNoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<LienNote> UpdateLienNoteAsync(LienNote lien, CancellationToken cancellationToken = default);
    //List<LienNote> FiltrerLiensAvecNotes(List<LienNote> liens, NoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<List<LienNote>> GetLiensNotesByCoucheMetierAsync(Guid idCoucheMetier, LienNoteCoucheMetier coucheMetier, CancellationToken cancellationToken);
}
