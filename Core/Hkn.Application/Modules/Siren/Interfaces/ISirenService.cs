using Hkn.Application.Modules.Siren.Models;

namespace Hkn.Application.Modules.Siren.Interfaces;
public interface ISirenService
{
    Task<Etablissement?> GetEtablissementAsync(string siren, CancellationToken cancellationToken = default);
}
