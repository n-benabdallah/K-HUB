using Hkn.Application.Common.Models.Sirene;

namespace Hkn.Application.Common.Interfaces
{
    public interface ISireneService
    {
        Task<InformationsLegales> GetSirenInformationsAsync(
            int siren,
            CancellationToken cancellationToken = default
            );
    }
}
