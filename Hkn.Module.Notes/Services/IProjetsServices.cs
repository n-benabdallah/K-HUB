using Hkn.Module.Notes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
    public interface IProjetsServices
    {
        Task<IEnumerable<Projet>> GetProjetsAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default);
        Task<Projet> GetProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default);
        Task<Projet> CreateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default);
        Task<Projet> UpdateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default);
        Task<Projet> DeleteProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default);
    }
}
