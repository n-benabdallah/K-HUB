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
        Task<IEnumerable<Note>> GetNotesAsync(ClaimsPrincipal principal, CancellationToken cancellationToken);
        Task<Note> GetNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken);
        Task<Note> CreateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken);
        Task<Note> UpdateNoteAsync(ClaimsPrincipal principal, Note note, CancellationToken cancellationToken);
        Task<Note> DeleteNoteAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken);
    }
}
