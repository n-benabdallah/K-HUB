using Hkn.Application.Modules.Notes.Models;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Interfaces;

public interface INotesService
{
    Task<IEnumerable<Note>> GetNotesAsync(
            ClaimsPrincipal principal,
            bool includeCreatedBy = false,
            CancellationToken cancellationToken = default);

    Task<IEnumerable<Note>> GetNotesByRelatedAsync(
        ClaimsPrincipal principal,
        Guid projetId,
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default);

    Task<Note> GetNoteAsync(
        ClaimsPrincipal principal,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Note> CreateNoteAsync(
        ClaimsPrincipal principal,
        Note note,
        CancellationToken cancellationToken = default);

    Task<Note> UpdateNoteAsync(
        ClaimsPrincipal principal,
        Note note,
        CancellationToken cancellationToken = default);

    Task<Note> DeleteNoteAsync(
        ClaimsPrincipal principal,
        Guid id,
        CancellationToken cancellationToken = default);
}
