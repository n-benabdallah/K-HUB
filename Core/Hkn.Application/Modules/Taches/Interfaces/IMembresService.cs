using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Interfaces
{
    public interface IMembresService
    {
        Task<IEnumerable<Membre>> GetMembresAsync(
            CancellationToken cancellationToken = default);
    }
}
