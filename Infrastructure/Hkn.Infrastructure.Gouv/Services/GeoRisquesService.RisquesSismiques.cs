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
        internal Task<PaginatedResponse_ZonageSismique> GetRisquesSismiquesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _client.Zonage_sismiqueAsync(codeInsee, null, 1, 10, 50, cancellationToken);
        }

        internal Task<PaginatedResponse_ZonageSismique> GetRisquesSismiquesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return _client.Zonage_sismiqueAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
        }


        internal async Task<GeoRisques.ZonageSismique> GetRisquesSismiquesAsync(
            Dictionary<string, string> parameters,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.Null(parameters);

            var paramsDictionary = new Dictionary<string, string>
            {
                { "page", "1" },
                { "page_size", "10" },
                { "rayon", "10" },
            };

            string paramsString = await new FormUrlEncodedContent(paramsDictionary).ReadAsStringAsync(cancellationToken);

            var client = new GeoRisques.V1Client(_httpClient);

            var result = await _httpClient.GetFromJsonAsync<PaginatedResponse_ZonageSismique>(
                $"/api/v1/zonage_sismique?{paramsString}",
                cancellationToken);
            ArgumentNullException.ThrowIfNull(result);

            throw new NotImplementedException();
        }
    }
}
