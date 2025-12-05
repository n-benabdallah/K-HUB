using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Models;
using MediatR;
using Moq;
using NUnit.Framework;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class SirenControllerIntegrationTests
{
    private ApiFactory _factory = null!;
    private HttpClient _client = null!;
    private Mock<IMediator> _mediatorMock = null!;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        opts.Converters.Add(new JsonStringEnumConverter());
        return opts;
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new ApiFactory();
        _client = _factory.CreateClient();
        _mediatorMock = _factory.MediatorMock;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        _mediatorMock.Reset();
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task GET_api_Siren_siren_Should_Call_ObtenirSocieteQuery_And_Return_Societe()
    {
        // Arrange
        var siren = "123456789";
        var expected = new Societe
        {
            Siren = siren,
            Nom = "SOCIETE TEST"
        };

        ObtenirSocieteQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirSocieteQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Societe>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirSocieteQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var societe = await response.Content.ReadFromJsonAsync<Societe>(JsonOptions);
        societe.Should().NotBeNull();
        societe!.Should().BeEquivalentTo(expected);

        // Model binding / query envoyée
        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirSocieteQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_siege_Should_Call_ObtenirSiegeQuery_And_Return_Siege()
    {
        // Arrange
        var siren = "123456789";
        var expected = new Siege
        {
            Siret = "12345678900019",
            EstSiege = true
        };

        ObtenirSiegeQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirSiegeQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Siege>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirSiegeQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/siege");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var siege = await response.Content.ReadFromJsonAsync<Siege>(JsonOptions);
        siege.Should().NotBeNull();
        siege!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirSiegeQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_dirigeants_Should_Call_ObtenirDirigeantsQuery_And_Return_List_Of_Dirigeants()
    {
        // Arrange
        var siren = "123456789";
        var expected = new List<Dirigeant>
        {
            new()
            {
                Qualite = "Gérant"
            }
        };

        ObtenirDirigeantsQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirDirigeantsQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Dirigeant>>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirDirigeantsQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/dirigeants");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dirigeants = await response.Content.ReadFromJsonAsync<List<Dirigeant>>(JsonOptions);
        dirigeants.Should().NotBeNull();
        dirigeants!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirDirigeantsQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_fermee_Should_Call_SocieteEstFermeeQuery_And_Return_Bool()
    {
        // Arrange
        var siren = "123456789";
        const bool expected = true;

        SocieteEstFermeeQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SocieteEstFermeeQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<bool>, CancellationToken>((req, _) =>
            {
                sentQuery = (SocieteEstFermeeQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/fermee");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var fermee = await response.Content.ReadFromJsonAsync<bool>(JsonOptions);
        fermee.Should().Be(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SocieteEstFermeeQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_coordonnees_Should_Call_ObtenirCoordonneesPostalesQuery_And_Return_Coordonnees()
    {
        // Arrange
        var siren = "123456789";
        var expected = new CoordonneesPostales
        {
            CodePostal = "75002",
            LibelleCommune = "PARIS",
            Adresse = "10 RUE TEST"
        };

        ObtenirCoordonneesPostalesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirCoordonneesPostalesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<CoordonneesPostales>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirCoordonneesPostalesQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/coordonnees");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var coord = await response.Content.ReadFromJsonAsync<CoordonneesPostales>(JsonOptions);
        coord.Should().NotBeNull();
        coord!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirCoordonneesPostalesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_etablissements_Should_Call_ObtenirEtablissementsQuery_And_Return_List_Of_Etablissements()
    {
        // Arrange
        var siren = "123456789";
        var expected = new List<Etablissement>
        {
            new()
            {
                Siret = "12345678900019",
                EstSiege = true
            },
            new()
            {
                Siret = "12345678900027",
                EstSiege = false
            }
        };

        ObtenirEtablissementsQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirEtablissementsQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Etablissement>>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirEtablissementsQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/etablissements");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var etablissements = await response.Content.ReadFromJsonAsync<List<Etablissement>>(JsonOptions);
        etablissements.Should().NotBeNull();
        etablissements!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirEtablissementsQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_chiffre_affaires_annee_Should_Call_ObtenirChiffreAffairesQuery_And_Return_FinanceParAnnee()
    {
        // Arrange
        var siren = "123456789";
        var annee = "2021";

        var expected = new FinanceParAnnee
        {
            Annee = 2021,
            ChiffreAffaire = 1_000_000,
            ResultatNet = 200_000
        };

        ObtenirChiffreAffairesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirChiffreAffairesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<FinanceParAnnee>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirChiffreAffairesQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/chiffre-affaires/{annee}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var finance = await response.Content.ReadFromJsonAsync<FinanceParAnnee>(JsonOptions);
        finance.Should().NotBeNull();
        finance!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);
        sentQuery.Annee.Should().Be(annee);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirChiffreAffairesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Siren_siren_effectif_Should_Call_ObtenirEffectifQuery_And_Return_EffectifSalarie()
    {
        // Arrange
        var siren = "123456789";
        var expected = new EffectifSalarie
        {
            TrancheEffectif = "01",
            Effectif = "1 ou 2 salariés",
            Annee = 2022
        };

        ObtenirEffectifQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ObtenirEffectifQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<EffectifSalarie>, CancellationToken>((req, _) =>
            {
                sentQuery = (ObtenirEffectifQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Siren/{siren}/effectif");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var effectif = await response.Content.ReadFromJsonAsync<EffectifSalarie>(JsonOptions);
        effectif.Should().NotBeNull();
        effectif!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Siren.Should().Be(siren);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ObtenirEffectifQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
