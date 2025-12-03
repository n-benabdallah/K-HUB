using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Moq;
using NUnit.Framework;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class RelancesControllerIntegrationTests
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

    // --------------------------------------------------------------------
    // POST api/Relances  -> CreerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task POST_api_Relances_Should_Bind_Command_And_Return_Ok()
    {
        // Arrange
        var expected = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(10)
        };

        CreerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerRelanceCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(10),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Relances", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        relance.Should().NotBeNull();
        relance!.Should().BeEquivalentTo(expected);

        // Vérif model binding
        sentCommand.Should().NotBeNull();
        sentCommand!.Statut.Should().Be(command.Statut);
        sentCommand.Type.Should().Be(command.Type);
        sentCommand.Frequence.Should().Be(command.Frequence);
        sentCommand.Methode.Should().Be(command.Methode);
        sentCommand.DebutDate.Should().Be(command.DebutDate);
        sentCommand.FinDate.Should().Be(command.FinDate);
        sentCommand.CoucheMetier.Should().Be(command.CoucheMetier);
        sentCommand.CoucheMetierId.Should().Be(command.CoucheMetierId);
        sentCommand.Module.Should().Be(command.Module);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/{id}  -> RecupererRelanceId
    // --------------------------------------------------------------------

    [Test]
    public async Task GET_api_Relances_id_Should_Call_Query_And_Return_Relance()
    {
        // Arrange
        var id = Guid.NewGuid();

        var relance = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Prevu,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(5)
        };

        var lien = new LienRelance
        {
            Id = id,
            ModuleId = relance.ModuleId,
            Module = LienRelanceModule.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Relance = relance
        };

        RecupererRelanceParIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererRelanceParIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<LienRelance>, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererRelanceParIdQuery)req;
            })
            .ReturnsAsync(lien);

        // Act
        var response = await _client.GetAsync($"/api/Relances/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returnedRelance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        returnedRelance.Should().NotBeNull();
        returnedRelance!.Should().BeEquivalentTo(relance);

        // Vérif query envoyée
        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererRelanceParIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/filtrer  -> FiltrerRelances
    // --------------------------------------------------------------------

    [Test]
    public async Task GET_api_Relances_filtrer_Should_Bind_RelanceFiltre_From_Query_And_Return_List()
    {
        // Arrange
        var expected = new List<Relance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Statut = RelanceStatut.Prevu,
                Type = RelanceType.Paiement,
                Frequence = RelanceFrequence.Quotidien,
                Methode = RelanceMethode.Mail,
                DebutDate = DateTimeOffset.Now.AddDays(1),
                FinDate = DateTimeOffset.Now.AddDays(5)
            }
        };

        FiltrerRelancesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerRelancesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Relance>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerRelancesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Relances/filtrer" +
            "?Statut=Prevu" +
            "&Type=Paiement" +
            "&Frequence=Quotidien" +
            "&Methode=Mail";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relances = await response.Content.ReadFromJsonAsync<List<Relance>>(JsonOptions);
        relances.Should().NotBeNull();
        relances!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(RelanceStatut.Prevu);
        sentQuery.Filtre.Type.Should().Be(RelanceType.Paiement);
        sentQuery.Filtre.Frequence.Should().Be(RelanceFrequence.Quotidien);
        sentQuery.Filtre.Methode.Should().Be(RelanceMethode.Mail);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerRelancesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/filtrer-liens  -> FiltrerLiensRelances
    // --------------------------------------------------------------------

    [Test]
    public async Task GET_api_Relances_filtrer_liens_Should_Bind_LienRelanceFiltre_And_Return_Liens()
    {
        // Arrange
        var coucheMetierId = Guid.NewGuid();
        var suppressionToken = Guid.NewGuid();

        var expected = new List<LienRelance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienRelanceModule.ModuleRelances,
                CoucheMetier = LienRelanceCoucheMetier.Dossier,
                CoucheMetierId = coucheMetierId,
                SuppressionToken = suppressionToken
            }
        };

        FiltrerLiensRelancesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerLiensRelancesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<LienRelance>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerLiensRelancesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Relances/filtrer-liens" +
            $"?coucheMetierId={coucheMetierId}" +
            $"&coucheMetier={LienRelanceCoucheMetier.Dossier}" +
            $"&suppressionToken={suppressionToken}";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var liens = await response.Content.ReadFromJsonAsync<List<LienRelance>>(JsonOptions);
        liens.Should().NotBeNull();
        liens!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.CoucheMetierId.Should().Be(coucheMetierId);
        sentQuery.Filtre.CoucheMetier.Should().Be(LienRelanceCoucheMetier.Dossier);
        sentQuery.Filtre.SuppressionToken.Should().Be(suppressionToken);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerLiensRelancesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/reprogrammer  -> ReprogrammerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task POST_api_Relances_id_reprogrammer_Should_Bind_ReprogrammerRelanceCommand_And_Return_Relance()
    {
        // Arrange
        var relance = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Prevu,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(5),
            FinDate = DateTimeOffset.Now.AddDays(30)
        };

        var command = new ReprogrammerRelanceCommand { Relance = relance };

        ReprogrammerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ReprogrammerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (ReprogrammerRelanceCommand)req;
            })
            .ReturnsAsync(relance);

        var url = $"/api/Relances/{relance.Id}/reprogrammer";

        // Act
        var response = await _client.PostAsJsonAsync(url, command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(relance);

        sentCommand.Should().NotBeNull();
        sentCommand!.Relance.Should().NotBeNull();
        sentCommand.Relance!.Id.Should().Be(relance.Id);
        sentCommand.Relance.ModuleId.Should().Be(relance.ModuleId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ReprogrammerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/envoyer  -> LancerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task POST_api_Relances_id_envoyer_Should_Call_LancerRelanceCommand_And_Return_Relance()
    {
        // Attention : paramètre [FromQuery] Guid id dans le controller
        // => on doit passer ?id= dans l’URL.
        var moduleId = Guid.NewGuid();

        var expected = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.UniqueImmediat,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now
        };

        LancerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<LancerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (LancerRelanceCommand)req;
            })
            .ReturnsAsync(expected);

        var url = $"/api/Relances/{moduleId}/envoyer?id={moduleId}";

        // Act
        var response = await _client.PostAsync(url, content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        relance.Should().NotBeNull();
        relance!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.ModuleId.Should().Be(moduleId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<LancerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/terminer  -> TerminerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task POST_api_Relances_id_terminer_Should_Call_TerminerRelanceCommand_And_Return_Relance()
    {
        var id = Guid.NewGuid();

        var expected = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Termine,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(-10),
            FinDate = DateTimeOffset.Now
        };

        TerminerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<TerminerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (TerminerRelanceCommand)req;
            })
            .ReturnsAsync(expected);

        var url = $"/api/Relances/{id}/terminer?id={id}";

        // Act
        var response = await _client.PostAsync(url, content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        relance.Should().NotBeNull();
        relance!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<TerminerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/annuler  -> AnnulerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task POST_api_Relances_id_annuler_Should_Call_AnnulerRelanceCommand_And_Return_Relance()
    {
        var id = Guid.NewGuid();

        var expected = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Annule,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(30)
        };

        AnnulerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AnnulerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (AnnulerRelanceCommand)req;
            })
            .ReturnsAsync(expected);

        var url = $"/api/Relances/{id}/annuler?id={id}";

        // Act
        var response = await _client.PostAsync(url, content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        relance.Should().NotBeNull();
        relance!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<AnnulerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // DELETE api/Relances/{id}  -> SupprimerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task DELETE_api_Relances_id_Should_Call_SupprimerRelanceCommand_And_Return_Relance()
    {
        var id = Guid.NewGuid();

        var expected = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now.AddDays(5)
        };

        SupprimerRelanceCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerRelanceCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Relance>, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerRelanceCommand)req;
            })
            .ReturnsAsync(expected);

        // Attention : le controller a [FromQuery] Guid id, pas [FromRoute]
        var url = $"/api/Relances/{id}?id={id}";

        // Act
        var response = await _client.DeleteAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relance = await response.Content.ReadFromJsonAsync<Relance>(JsonOptions);
        relance.Should().NotBeNull();
        relance!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerRelanceCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
