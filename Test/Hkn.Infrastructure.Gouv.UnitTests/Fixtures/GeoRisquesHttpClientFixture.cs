using RichardSzalay.MockHttp;
using System.Text.Json.Serialization;
using System.Text.Json;
using Hkn.Infrastructure.Gouv.Models.GeoRisques;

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

            mockHttpMessageHandler.When(HttpMethod.Get, "https://www.georisques.gouv.fr/api/v1/zonage_sismique?latlon=4.8287033569842714%2C45.75631529193423&page=1&page_size=10&rayon=1000")
            .Respond("application/json", jsonResponseContent);

            var httpClient = new HttpClient(mockHttpMessageHandler);
            httpClient.BaseAddress = new Uri("https://www.georisques.gouv.fr");
            HttpClient = httpClient;
        }

        internal static Response<List<Risque>> GetResponseSample()
        {
            return new Response<List<Risque>>
            {
                Results = 1,
                Page = 1,
                TotalPages = 1,
                Data = new List<Risque>
                {
                    new Risque
                    {
                        CodeInsee = "69123",
                        CodeZone = "2",
                        LibelleCommune = "Lyon",
                        ZoneSismicite = "2 - FAIBLE"
                    }
                }
            };
        }
    }
}
