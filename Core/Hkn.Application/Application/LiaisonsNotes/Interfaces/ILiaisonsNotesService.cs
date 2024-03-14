using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;

namespace Hkn.Application.Application.LiaisonsNotes.Interfaces;
public interface ILiaisonsNotesService
{
    Task<LiaisonNote> CreateLinkAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
    Task<LiaisonNote> GetLiaisonNotesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LiaisonNote>> FiltrerLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<LiaisonNote> UpdateLinkAsync(LiaisonNote liaison, CancellationToken cancellationToken = default);
}
