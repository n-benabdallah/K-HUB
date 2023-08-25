using Ardalis.GuardClauses;
using Hkn.Application.Common.Models.Sirene;
using Hkn.Infrastructure.Gouv.Models.GeoRisques;
using System.Net.Http.Json;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        internal Task<InformationsLegales> GetRisquesSismiquesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return GetRisquesSismiquesAsync(new Dictionary<string, string>
            {
                { "code_insee", $"{codeInsee}" }
            }, cancellationToken);
        }

        internal Task<InformationsLegales> GetRisquesSismiquesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return GetRisquesSismiquesAsync(new Dictionary<string, string>
            {
                { "latlon", $"{latitude},{longitude}" }
            }, cancellationToken);
        }


        internal async Task<InformationsLegales> GetRisquesSismiquesAsync(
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

            var result = await _httpClient.GetFromJsonAsync<Response<List<Risque>>>(
                $"/api/v1/zonage_sismique?{paramsString}",
                cancellationToken);
            ArgumentNullException.ThrowIfNull(result);

            throw new NotImplementedException();
        }
    }
}
