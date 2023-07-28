using Hkn.Module.Notes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
    public interface INotesServices
    {
        Task<IEnumerable<Note>> GetNotesAsync(
            ClaimsPrincipal principal,
            bool includeCreatedBy = false,
            CancellationToken cancellationToken = default);
        Task<IEnumerable<Note>> GetNotesByRelatedAsync(
            ClaimsPrincipal principal, 
            Guid id,
            bool includeCreatedBy = false,
            CancellationToken cancellationToken = default);
        Task<Note> GetNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default);
        Task<Note> CreateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default);
        Task<Note> UpdateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken = default);
        Task<Note> DeleteNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default);
    }
}
