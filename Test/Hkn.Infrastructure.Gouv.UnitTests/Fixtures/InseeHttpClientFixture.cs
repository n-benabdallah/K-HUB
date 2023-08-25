using Hkn.Infrastructure.Gouv.Models;
using Hkn.Infrastructure.Gouv.Models.Adresse;
using Hkn.Infrastructure.Gouv.Models.Sirene;
using RichardSzalay.MockHttp;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Infrastructure.Gouv.UnitTests.Fixtures
{
    public class InseeHttpClientFixture
    {
        public required HttpClient HttpClient { get; set; }

        public InseeHttpClientFixture()
        {
            var mockHttpMessageHandler = new MockHttpMessageHandler();

            var responseContent = GetResponseSample();
            var jsonResponseContent = JsonSerializer.Serialize(responseContent, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            });

            mockHttpMessageHandler.When(HttpMethod.Get, "https://api.insee.fr/entreprises/sirene/V3/siren/853153062")
            .Respond("application/json", jsonResponseContent);

            var httpClient = new HttpClient(mockHttpMessageHandler);
            httpClient.BaseAddress = new Uri("https://api.insee.fr");
            HttpClient = httpClient;
        }

        internal static Response GetResponseSample()
        {
            return new Response()
            {
                Header = new Header
                {
                    Message = "OK",
                    Statut = 200
                },
                UniteLegale = new UniteLegale
                {
                    Siren = "853153062",
                    StatutDiffusionUniteLegale = "O",
                    DateCreationUniteLegale = new DateOnly(2019, 08, 10),
                    TrancheEffectifsUniteLegale = "00",
                    AnneeEffectifsUniteLegale = "2020",
                    DateDernierTraitementUniteLegale = 
                    new DateTimeOffset(2022, 08, 29, 10, 36, 35, TimeSpan.FromHours(1)),
                    NombrePeriodesUniteLegale = 7,
                    CategorieEntreprise = "PME",
                    AnneeCategorieEntreprise = "2020",
                    PeriodesUniteLegale = new List<PeriodeUniteLegale>
                    {
                        new PeriodeUniteLegale
                        {
                            DateDebut = new DateOnly(2022, 05, 31),
                            EtatAdministratifUniteLegale = "A",
                            ChangementEtatAdministratifUniteLegale = false,
                            DenominationUniteLegale = "Hoken",
                            ChangementDenominationUniteLegale = false,
                            CategorieJuridiqueUniteLegale = "5710",
                            ChangementCategorieJuridiqueUniteLegale = false,
                            ActivitePrincipaleUniteLegale = "66.22Z",
                            ChangementActivitePrincipaleUniteLegale = false,
                            NomenclatureActivitePrincipaleUniteLegale = "NAFRev2",
                            NicSiegeUniteLegale = "00031",
                            ChangementNicSiegeUniteLegale = false,
                            EconomieSocialeSolidaireUniteLegale = "N",
                            ChangementEconomieSocialeSolidaireUniteLegale = false,
                            SocieteMissionUniteLegale = "N",
                            ChangementSocieteMissionUniteLegale = false,
                            CaractereEmployeurUniteLegale = "N",
                            ChangementCaractereEmployeurUniteLegale = false,
                            ChangementDenominationUsuelleUniteLegale = false,
                            ChangementNomUniteLegale = false,
                            ChangementNomUsageUniteLegale = false
                        }
                    }
                }
            };
        }
    }
}
