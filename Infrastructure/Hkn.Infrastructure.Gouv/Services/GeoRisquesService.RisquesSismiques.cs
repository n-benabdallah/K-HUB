using Ardalis.GuardClauses;
using GeoRisques;
using Hkn.Application.Common.Models.Sirene;
using Hkn.Infrastructure.Gouv.Models.GeoRisques;
using System.Globalization;
using System.Net.Http.Json;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        public Task<PaginatedResponse_ZonageSismique> GetRisquesSismiquesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _client.Zonage_sismiqueAsync(codeInsee, null, 1, 10, 50, cancellationToken);
        }

        public Task<PaginatedResponse_ZonageSismique> GetRisquesSismiquesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return _client.Zonage_sismiqueAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
        }
    }
}
