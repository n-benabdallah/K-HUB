using Hkn.Application.Temporaries.Projets.Models;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Interfaces;

public interface IProjetsService
{
    Task<IEnumerable<Projet>> GetProjetsAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default);

    Task<Projet> GetProjetAsync(
        ClaimsPrincipal principal,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Projet> CreateProjetAsync(
        ClaimsPrincipal principal,
        Projet projet,
        CancellationToken cancellationToken = default);

    Task<Projet> UpdateProjetAsync(
        ClaimsPrincipal principal,
        Projet projet,
        CancellationToken cancellationToken = default);

    Task<Projet> DeleteProjetAsync(
        ClaimsPrincipal principal,
        Guid id,
        CancellationToken cancellationToken = default);
}
