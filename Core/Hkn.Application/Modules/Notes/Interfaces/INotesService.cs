using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface INotesService
{
    Task<Note> CreateNoteAsync(CreerNoteCommand note, CancellationToken cancellationToken = default);
    Task<Note> DeleteNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> RestoreNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note> UpdateNoteAsync(Note note, CancellationToken cancellationToken = default);
    Task<List<Note>> FilterNotesAsync(Filtre filtre, CancellationToken cancellationToken = default);
}

