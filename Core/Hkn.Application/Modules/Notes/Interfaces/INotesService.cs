using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;
public interface INotesService
{
    Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default);
}
