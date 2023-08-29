using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Temporaries.Projets.Interfaces;

public interface IProjetsService
{
    Task<IEnumerable<Projet>> GetProjetsAsync(
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Projet>> GetProjetsAsync(
        IEnumerable<Guid> projetIds,
        CancellationToken cancellationToken = default);

    Task<Projet> GetProjetAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Projet> CreateProjetAsync(
        Projet projet,
        CancellationToken cancellationToken = default);

    Task<Projet> UpdateProjetAsync(
        Projet projet,
        CancellationToken cancellationToken = default);

    Task<Projet> DeleteProjetAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
