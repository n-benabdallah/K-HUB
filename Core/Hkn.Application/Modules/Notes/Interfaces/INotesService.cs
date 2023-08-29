using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Interfaces;

public interface INotesService
{
    Task<IEnumerable<Note>> GetNotesAsync(
            bool includeCreatedBy = false,
            CancellationToken cancellationToken = default);

    Task<IEnumerable<Note>> GetNotesByRelatedAsync(
        Guid projetId,
        string? relatedTypes = null,
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default);

    Task<Note> GetNoteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Note> CreateNoteAsync(
        Note note,
        CancellationToken cancellationToken = default);

    Task<Note> UpdateNoteAsync(
        Note note,
        CancellationToken cancellationToken = default);

    Task<Note> DeleteNoteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
