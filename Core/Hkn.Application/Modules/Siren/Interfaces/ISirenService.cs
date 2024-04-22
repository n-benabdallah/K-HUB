using Hkn.Application.Modules.Siren.Models;

namespace Hkn.Application.Modules.Siren.Interfaces;
public interface ISirenService
{
    Task<Siege?> GetSiegeAsync(string siren, CancellationToken cancellationToken = default);
    Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default);
    Task<List<Etablissement>?> GetEtablissementsAsync(string siren, CancellationToken cancellationToken = default);
    Task<bool?> IsFermeeAsync(string siren, CancellationToken cancellationToken = default);
    Task<CoordonneesPostales?> GetCoordonneesPostalesAsync(string siren, CancellationToken cancellationToken = default);
    Task<Societe?> GetSocieteAsync(string siren, CancellationToken cancellationToken = default);
    Task<List<FinanceParAnnee>?> GetFinancesAsync(string siren, CancellationToken cancellationToken = default);
    Task<EffectifSalarie?> GetEffectifAsync(string siren, CancellationToken cancellationToken = default);
}
