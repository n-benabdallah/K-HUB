using Hkn.Application.CoucheCourtiers.Models.Groupements;

namespace Hkn.Application.CoucheCourtiers.Interfaces;
public partial interface ICourtierService
{
    // Groupement
    Task<Groupement> CreateGroupementAsync(Groupement groupement, CancellationToken cancellationToken = default);
    Task<Groupement> UpdateGroupementAsync(Groupement groupement, CancellationToken cancellationToken = default);
    Task<Groupement> SoftDeleteGroupementAsync(Guid id, Guid suppressionToken, CancellationToken cancellationToken = default);
    Task<Groupement> SoftRestoreGroupementAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Groupement> GetGroupementByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Groupement>> FilterGroupementsAsync(GroupementFiltre filtre, Guid? agenceId, CancellationToken cancellationToken = default);

    // Groupement_Agence
    Task<Groupement_Agence> CreateGroupement_AgenceAsync(Groupement_Agence groupement_agence, CancellationToken cancellationToken = default);
    Task<Groupement_Agence> DeleteGroupement_AgenceAsync(Guid groupementId, Guid agenceId, CancellationToken cancellationToken = default);
    Task<Groupement_Agence> GetGroupement_AgenceByIdAsync(Guid groupementId, Guid agenceId, CancellationToken cancellationToken = default);
    Task<List<Groupement_Agence>> FilterGroupements_AgencesAsync(Groupement_AgenceFiltre filtre, CancellationToken cancellationToken = default);
}
