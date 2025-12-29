using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.ContractTests.Controller;

[TestFixture]
public class TachesControllerIntegrationTests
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
    public async Task POST_api_Taches_Should_Bind_Command_And_Return_Ok()
    {
        // Arrange
        var expectedTache = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = "integration test",
            Description = "desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        CreerTacheCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTacheCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTacheCommand)req;
            })
            .ReturnsAsync(expectedTache);

        var command = new CreerTacheCommand
        {
            Titre = "integration test",
            Description = "desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreateurID = Guid.NewGuid()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Taches", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        tache.Should().NotBeNull();
        tache!.Should().BeEquivalentTo(expectedTache);

        // Vérifie le model binding sur CreerTacheCommand
        sentCommand.Should().NotBeNull();
        sentCommand!.Titre.Should().Be(command.Titre);
        sentCommand.Description.Should().Be(command.Description);
        sentCommand.Statut.Should().Be(command.Statut);
        sentCommand.Criticite.Should().Be(command.Criticite);
        sentCommand.Type.Should().Be(command.Type);
        sentCommand.Categorie.Should().Be(command.Categorie);
        sentCommand.Module.Should().Be(command.Module);
        sentCommand.CoucheMetier.Should().Be(command.CoucheMetier);
        sentCommand.CoucheMetierId.Should().Be(command.CoucheMetierId);
        sentCommand.CreateurID.Should().Be(command.CreateurID);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTacheCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Taches_id_Should_Call_Query_And_Return_LienTache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new LienTache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        RecupererTacheByIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererTacheByIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<LienTache>, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererTacheByIdQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Taches/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var lien = await response.Content.ReadFromJsonAsync<LienTache>(JsonOptions);
        lien.Should().NotBeNull();
        lien!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererTacheByIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Taches_id_Should_Bind_ModifierTacheCommand_And_Return_Tache()
    {
        // Arrange
        var tache = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = "modified",
            Description = "desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var command = new ModifierTacheCommand { Tache = tache };

        ModifierTacheCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTacheCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTacheCommand)req;
            })
            .ReturnsAsync(tache);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Taches/{tache.Id}", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returnedTache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        returnedTache.Should().NotBeNull();
        returnedTache!.Should().BeEquivalentTo(tache);

        sentCommand.Should().NotBeNull();
        sentCommand!.Tache.Should().NotBeNull();
        sentCommand.Tache!.Id.Should().Be(tache.Id);
        sentCommand.Tache.Titre.Should().Be(tache.Titre);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTacheCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DELETE_api_Taches_id_Should_Call_SupprimerTacheCascadeCommand_And_Return_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "to delete",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        SupprimerTacheCascadeCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerTacheCascadeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerTacheCascadeCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.DeleteAsync($"/api/Taches/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerTacheCascadeCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Taches_filtrer_Should_Bind_TacheFiltre_From_Query_And_Return_Taches()
    {
        // Arrange
        var expected = new List<Tache>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Titre = "abc",
                Statut = TacheStatut.Brouillon,
                Criticite = TacheCriticite.Normal,
                Type = TacheType.Etude,
                Categorie = TacheCategorie.Production
            }
        };

        FiltrerTachesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTachesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Tache>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTachesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Taches/filtrer" +
            "?Statut=Brouillon" +
            "&Criticite=Normal" +
            "&Type=Etude" +
            "&Categorie=Production" +
            "&Titre=abc";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var taches = await response.Content.ReadFromJsonAsync<List<Tache>>(JsonOptions);
        taches.Should().NotBeNull();
        taches!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(TacheStatut.Brouillon);
        sentQuery.Filtre.Criticite.Should().Be(TacheCriticite.Normal);
        sentQuery.Filtre.Type.Should().Be(TacheType.Etude);
        sentQuery.Filtre.Categorie.Should().Be(TacheCategorie.Production);
        sentQuery.Filtre.Titre.Should().Be("abc");

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTachesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Taches_filtrer_liens_Should_Bind_All_Query_Params_And_Return_Liens()
    {
        // Arrange
        var coucheMetierId = Guid.NewGuid();
        var createurId = Guid.NewGuid();

        var expected = new List<LienTache>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienTacheModule.ModuleTaches,
                CoucheMetier = LienTacheCoucheMetier.Dossier,
                CoucheMetierId = coucheMetierId
            }
        };

        FiltrerLiensTachesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerLiensTachesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<LienTache>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerLiensTachesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Taches/filtrer-liens" +
            $"?coucheMetierId={coucheMetierId}" +
            $"&coucheMetier={LienTacheCoucheMetier.Dossier}" +
            $"&createurId={createurId}" +
            "&Statut=Brouillon" +
            "&Criticite=Normal" +
            "&Type=Etude" +
            "&Categorie=Production" +
            "&Titre=abc";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var liens = await response.Content.ReadFromJsonAsync<List<LienTache>>(JsonOptions);
        liens.Should().NotBeNull();
        liens!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.CoucheMetierId.Should().Be(coucheMetierId);
        sentQuery.Filtre.CoucheMetier.Should().Be(LienTacheCoucheMetier.Dossier);
        sentQuery.Filtre.CreateurId.Should().Be(createurId);
        sentQuery.Filtre.TacheFiltre.Should().NotBeNull();
        sentQuery.Filtre.TacheFiltre!.Statut.Should().Be(TacheStatut.Brouillon);
        sentQuery.Filtre.TacheFiltre.Criticite.Should().Be(TacheCriticite.Normal);
        sentQuery.Filtre.TacheFiltre.Type.Should().Be(TacheType.Etude);
        sentQuery.Filtre.TacheFiltre.Categorie.Should().Be(TacheCategorie.Production);
        sentQuery.Filtre.TacheFiltre.Titre.Should().Be("abc");

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerLiensTachesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Taches_id_traiter_Should_Call_TraiterTacheCommand_And_Return_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.EnCours,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        TraiterTacheCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<TraiterTacheCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (TraiterTacheCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Taches/{id}/traiter", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        tache.Should().NotBeNull();
        tache!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<TraiterTacheCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Taches_id_suspendre_Should_Call_SuspendreTacheCommand_And_Return_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.EnAttente,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        SuspendreTacheCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SuspendreTacheCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (SuspendreTacheCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Taches/{id}/suspendre", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        tache.Should().NotBeNull();
        tache!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SuspendreTacheCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Taches_id_restaurer_Should_Call_RestaurerTacheCascadeCommand_And_Return_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        RestaurerTacheCascadeCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RestaurerTacheCascadeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (RestaurerTacheCascadeCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Taches/{id}/restaurer", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        tache.Should().NotBeNull();
        tache!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RestaurerTacheCascadeCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Taches_id_affecter_Should_Bind_AffecterTacheCommand_From_Query_And_Return_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var personneId = Guid.NewGuid();

        var expected = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            PersonneAffecteeId = personneId,
            Statut = TacheStatut.EnCours,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        AffecterTacheCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AffecterTacheCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Tache>, CancellationToken>((req, _) =>
            {
                sentCommand = (AffecterTacheCommand)req;
            })
            .ReturnsAsync(expected);

        // Comme le command est en [FromQuery], on doit passer les paramètres en querystring.
        var url =
            $"/api/Taches/{id}/affecter" +
            $"?TacheId={id}" +
            $"&PersonneAffecteeId={personneId}";

        // Act
        var response = await _client.PostAsync(url, content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tache = await response.Content.ReadFromJsonAsync<Tache>(JsonOptions);
        tache.Should().NotBeNull();
        tache!.Should().BeEquivalentTo(expected);

        // Vérifie le binding du AffecterTacheCommand à partir de la query
        sentCommand.Should().NotBeNull();
        sentCommand!.TacheId.Should().Be(id);
        sentCommand.PersonneAffecteeId.Should().Be(personneId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<AffecterTacheCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}