using Hkn.Application.Application.LiaisonsTaches.Models;

namespace Hkn.Application.Application.LiaisonsTaches.Interfaces;
public interface ILiaisonsTachesService
{
    Task<LiaisonTache> CreateLinkAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
    //Task<LiaisonNote> GetLiaisonNotesIdAsync(Guid id, CancellationToken cancellationToken = default);
    //Task<List<LiaisonNote>> FiltrerLiaisonsNotesAsync(LiaisonNoteFiltre filtre, CancellationToken cancellationToken = default);
    Task<LiaisonTache> UpdateLinkAsync(LiaisonTache liaison, CancellationToken cancellationToken = default);
}
