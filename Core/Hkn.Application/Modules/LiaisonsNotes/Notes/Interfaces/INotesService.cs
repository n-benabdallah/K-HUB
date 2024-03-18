using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
public interface INotesService
{
    Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> GetNoteIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Note> GetNoteExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default);
    Task<List<Note>> FilterNotesAsync(NoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<List<Note>> ListNotesIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}

