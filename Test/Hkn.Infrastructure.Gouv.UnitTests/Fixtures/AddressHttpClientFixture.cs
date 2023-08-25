using Hkn.Infrastructure.Gouv.Models;
using Hkn.Infrastructure.Gouv.Models.Adresse;
using RichardSzalay.MockHttp;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.UnitTests.Fixtures
{
    public class AddressHttpClientFixture
    {
        public required HttpClient HttpClient { get; set; }

        public AddressHttpClientFixture()
        {
            var mockHttpMessageHandler = new MockHttpMessageHandler();

            var responseContent = GetResponseSample();
            var jsonResponseContent = JsonSerializer.Serialize(responseContent, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            });

            mockHttpMessageHandler.When(HttpMethod.Get, "https://api-adresse.data.gouv.fr/search?q=17+rue+sala&limit=15")
            .Respond("application/json", jsonResponseContent);

            var httpClient = new HttpClient(mockHttpMessageHandler);
            httpClient.BaseAddress = new Uri("https://api-adresse.data.gouv.fr");
            HttpClient = httpClient;
        }

        internal static FeatureCollection GetResponseSample()
        {
            return new FeatureCollection
            {
                Type = "FeatureCollection",
                Version = "draft",
                Features = new List<Feature>
                {
                    new Feature
                    {
                        Type = "Feature",
                        Geometry = new Geometry
                        {
                            Type = "Point",
                            Coordinates = new double[] { 4.828632, 45.756189 }
                        },
                        Properties = new Properties
                        {
                            Label = "17 Rue Sala 69002 Lyon",
                            Score = 0.9682054545454545,
                            HouseNumber = "17",
                            Id = "69382_6655_00017",
                            Name = "17 Rue Sala",
                            PostCode = "69002",
                            CityCode = "69382",
                            X = 842137.53,
                            Y = 6519044.44,
                            City = "Lyon",
                            District = "Lyon 2e Arrondissement",
                            Context = "69, Rhône, Auvergne-Rhône-Alpes",
                            Type = "housenumber",
                            Importance = 0.65026,
                            Street = "Rue Sala"
                        }
                    }
                }
            };
        }
    }
}
