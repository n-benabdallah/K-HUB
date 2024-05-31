using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface INotesService
{
    Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default); // TODO via id
    Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default); // TODO via id
    Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> GetNoteIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Note> GetNoteApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<List<Note>> FilterNotesAsync(NoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<List<Note>> ListNotesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}

