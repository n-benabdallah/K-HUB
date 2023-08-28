using Ardalis.GuardClauses;
using GeoRisques;
using Hkn.Application.Common.Models.RisquesGeographiques;
using System.Globalization;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        public async Task<List<RisqueInondation>> GetZonesInondablesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            var result = await _gasparClient.AziAsync(codeInsee, null, 1, 10, 50, cancellationToken);
            return _mapper.Map<List<RisqueInondation>>(result.Data);
        }

        public async Task<List<RisqueInondation>> GetZonesInondablesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            var result = await _gasparClient.AziAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
            return _mapper.Map<List<RisqueInondation>>(result.Data);
        }

        public Task<PaginatedResponse_Tri> GetTerritoiresRisquesImportantsInondationAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _gasparClient.TriAsync(codeInsee, null, 1, 10, 50, cancellationToken);
        }

        public Task<PaginatedResponse_Tri> GetTerritoiresRisquesImportantsInondationAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return _gasparClient.TriAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
        }
    }
}
