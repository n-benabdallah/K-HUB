using Hkn.Module.Relances.Models;

namespace Hkn.Module.Relances.Interfaces;
public interface ILiensHangfireRelancesService
{
    Task<LienHangfireRelance> CreateLienHangfireRelanceAsync(LienHangfireRelance lien, CancellationToken cancellationToken = default);
    Task<LienHangfireRelance> GetLienHangfireRelanceByIdsAsync(string hangfireId, Guid moduleId, CancellationToken cancellationToken = default);
    Task<List<LienHangfireRelance>> FilterLiensHangfireRelancesAsync(string? hangfireId, Guid? moduleId);
    string? RecupererDernierHangfireIdAsync(Guid moduleId);
}
