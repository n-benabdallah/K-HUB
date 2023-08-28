using Ardalis.GuardClauses;
using GeoRisques;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        public Task<PaginatedResponse_Radon> GetRadonAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _client.RadonAsync(codeInsee, 1, 50, cancellationToken);
        }
    }
}
