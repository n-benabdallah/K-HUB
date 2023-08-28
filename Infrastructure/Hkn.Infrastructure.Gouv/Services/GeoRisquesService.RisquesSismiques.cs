using Ardalis.GuardClauses;
using GeoRisques;
using Hkn.Application.Common.Models.RisquesGeographiques;
using System.Globalization;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        public async Task<List<RisqueSismique>> GetRisquesSismiquesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            var result = await _client.Zonage_sismiqueAsync(codeInsee, null, 1, 10, 50, cancellationToken);
            return _mapper.Map<List<RisqueSismique>>(result.Data);
        }

        public async Task<List<RisqueSismique>> GetRisquesSismiquesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            var result = await _client.Zonage_sismiqueAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
            return _mapper.Map<List<RisqueSismique>>(result.Data);
        }
    }
}
