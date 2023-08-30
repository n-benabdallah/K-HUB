using GeoRisques;
using RichardSzalay.MockHttp;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.UnitTests.Fixtures
{
    public class GeoRisquesHttpClientFixture
    {
        public required HttpClient HttpClient { get; set; }

        public GeoRisquesHttpClientFixture()
        {
            var mockHttpMessageHandler = new MockHttpMessageHandler();

            var responseContent = GetResponseSample();
            var jsonResponseContent = JsonSerializer.Serialize(responseContent, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            });

            mockHttpMessageHandler.When(HttpMethod.Get, "https://www.georisques.gouv.fr/api/v1/zonage_sismique?latlon=4.8287033569842714%2C45.75631529193423&page=1&page_size=10&rayon=50")
                .Respond("application/json", jsonResponseContent);

            var httpClient = new HttpClient(mockHttpMessageHandler);
            httpClient.BaseAddress = new Uri("https://www.georisques.gouv.fr");
            HttpClient = httpClient;
        }

        internal static PaginatedResponse_ZonageSismique GetResponseSample()
        {
            return new PaginatedResponse_ZonageSismique
            {
                Results = 1,
                Page = 1,
                Total_pages = 1,
                Data = new List<ZonageSismique>
                {
                    new ZonageSismique
                    {
                        Code_insee = "69123",
                        Code_zone = "2",
                        Libelle_commune = "Lyon",
                        Zone_sismicite = "2 - FAIBLE"
                    }
                }
            };
        }
    }
}
