using Hkn.Application.Modules.Relances.Models;

namespace Hkn.Application.Modules.Relances.Interfaces;
public interface ILiaisonsHangfireRelancesService
{
    Task<LiaisonHangfireRelance> CreateLiaisonHangfireRelanceAsync(LiaisonHangfireRelance liaison, CancellationToken cancellationToken = default);
}
