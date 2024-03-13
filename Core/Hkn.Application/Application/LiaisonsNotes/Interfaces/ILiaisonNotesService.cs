using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
namespace Hkn.Application.Application.LiaisonsNotes.Interfaces;
public interface ILiaisonNotesService
{
    Task<LiaisonNotes> CreateLinkAsync(LiaisonNotes liaison, CancellationToken cancellationToken = default);
    Task<LiaisonNotes> GetLiaisonNotesIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<LiaisonNotes>> FiltrerLiaisonsNotesAsync(LiaisonNotesFiltre filtre, CancellationToken cancellationToken = default);
    Task<LiaisonNotes> UpdateLinkAsync(LiaisonNotes liaison, CancellationToken cancellationToken = default);
}
