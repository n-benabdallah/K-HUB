using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface INotesService
{
    Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> DeleteNoteAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<Note> RestoreNoteAsync(Guid id, CancellationToken cancellationToken = default); 
    Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> GetNoteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Note> GetNoteByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<List<Note>> FilterNotesAsync(NoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<List<Note>> ListNotesByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}

