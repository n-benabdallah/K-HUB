using FluentAssertions;
using Hkn.Application.Modules.Mandats.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.ContractTests.Controller;

[TestFixture]
public class TransactionsMandatControllerIntegrationTests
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

    private static Mandat CreateMandat()
    {
        return new Mandat
        {
            Id = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            ICS = "FRICS123456",
            RumId = "RUM-123456",
            DebutDate = DateTimeOffset.UtcNow
        };
    }

    #region POST /api/Transactions/mandats

    [Test]
    public async Task POST_api_Transactions_mandats_Should_Bind_Command_And_Return_Ok()
    {
        // Arrange
        var expected = CreateMandat();

        CreerMandatCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerMandatCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerMandatCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerMandatCommand
        {
            // required
            DossierId = Guid.NewGuid(),
            HokenRibId = Guid.NewGuid(),
            EstActif = true,

            // autres champs
            ClientRibId = expected.ClientRibId,
            ICS = expected.ICS,
            RumId = expected.RumId,
            DebutDate = expected.DebutDate
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/mandats", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var mandat = await response.Content.ReadFromJsonAsync<Mandat>(JsonOptions);
        mandat.Should().NotBeNull();
        mandat!.Should().BeEquivalentTo(expected);

        // Binding du command
        sentCommand.Should().NotBeNull();
        sentCommand!.DossierId.Should().Be(command.DossierId);
        sentCommand.HokenRibId.Should().Be(command.HokenRibId);
        sentCommand.EstActif.Should().Be(command.EstActif);
        sentCommand.ClientRibId.Should().Be(command.ClientRibId);
        sentCommand.ICS.Should().Be(command.ICS);
        sentCommand.RumId.Should().Be(command.RumId);
        sentCommand.DebutDate.Should().Be(command.DebutDate);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerMandatCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region GET /api/Transactions/mandats/{mandatId}

    [Test]
    public async Task GET_api_Transactions_mandats_id_Should_Call_Query_And_Return_Mandat()
    {
        // Arrange
        var mandatId = Guid.NewGuid();
        var expected = CreateMandat();

        RecupererMandatParIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererMandatParIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererMandatParIdQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Transactions/mandats/{mandatId}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var mandat = await response.Content.ReadFromJsonAsync<Mandat>(JsonOptions);
        mandat.Should().NotBeNull();
        mandat!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(mandatId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererMandatParIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region PUT /api/Transactions/mandats/{mandatId}

    [Test]
    public async Task PUT_api_Transactions_mandats_id_Should_Bind_ModifierMandatCommand_And_Return_Mandat()
    {
        // Arrange
        var mandat = CreateMandat();

        ModifierMandatCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierMandatCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierMandatCommand)req;
            })
            .ReturnsAsync(mandat);

        var command = new ModifierMandatCommand
        {
            Mandat = mandat
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/mandats/{mandat.Id}", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Mandat>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(mandat);

        sentCommand.Should().NotBeNull();
        sentCommand!.Mandat.Should().NotBeNull();
        sentCommand.Mandat!.Id.Should().Be(mandat.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierMandatCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region DELETE /api/Transactions/mandats/{id}

    [Test]
    public async Task DELETE_api_Transactions_mandats_id_Should_Call_SupprimerMandatCommand_And_Return_Mandat()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateMandat();

        SupprimerMandatCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerMandatCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerMandatCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.DeleteAsync($"/api/Transactions/mandats/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var mandat = await response.Content.ReadFromJsonAsync<Mandat>(JsonOptions);
        mandat.Should().NotBeNull();
        mandat!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerMandatCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region GET /api/Transactions/mandats/filtrer

    [Test]
    public async Task GET_api_Transactions_mandats_filtrer_Should_Call_FiltrerMandatsQuery_And_Return_List()
    {
        // Arrange
        var expected = new List<Mandat>
        {
            CreateMandat()
        };

        FiltrerMandatsQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerMandatsQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Mandat>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerMandatsQuery)req;
            })
            .ReturnsAsync(expected);

        // Pas de paramètres de filtre pour rester agnostique sur la forme de MandatFiltre
        var url = "/api/Transactions/mandats/filtrer";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var mandats = await response.Content.ReadFromJsonAsync<List<Mandat>>(JsonOptions);
        mandats.Should().NotBeNull();
        mandats!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        // On ne vérifie pas le détail du Filtre pour ne pas dépendre de la shape exacte de MandatFiltre

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerMandatsQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region POST /api/Transactions/mandats/{mandatId}/desactiver

    [Test]
    public async Task POST_api_Transactions_mandats_id_desactiver_Should_Call_DesactiverMandatCommand_And_Return_Mandat()
    {
        // Arrange
        var mandatId = Guid.NewGuid();
        var expected = CreateMandat();

        DesactiverMandatCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DesactiverMandatCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentCommand = (DesactiverMandatCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Transactions/mandats/{mandatId}/desactiver", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var mandat = await response.Content.ReadFromJsonAsync<Mandat>(JsonOptions);
        mandat.Should().NotBeNull();
        mandat!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.MandatId.Should().Be(mandatId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<DesactiverMandatCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}
