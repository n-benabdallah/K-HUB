using FluentAssertions;
using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.ContractTests.Controller;

[TestFixture]
public class TransactionsRibControllerIntegrationTests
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
    public async Task POST_api_Transactions_rib_Should_Bind_Command_And_Return_TransactionRib()
    {
        // Arrange
        var expectedRib = new TransactionRib
        {
            Id = Guid.NewGuid(),
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        CreerTransactionRibCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionRibCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<TransactionRib>, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionRibCommand)req;
            })
            .ReturnsAsync(expectedRib);

        var command = new CreerTransactionRibCommand
        {
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/rib", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var rib = await response.Content.ReadFromJsonAsync<TransactionRib>(JsonOptions);
        rib.Should().NotBeNull();
        rib!.Should().BeEquivalentTo(expectedRib);

        // Vérifier le model binding de CreerTransactionRibCommand
        sentCommand.Should().NotBeNull();
        sentCommand!.Type.Should().Be(command.Type);
        sentCommand.Titulaire.Should().Be(command.Titulaire);
        sentCommand.Domiciliation.Should().Be(command.Domiciliation);
        sentCommand.Iban.Should().Be(command.Iban);
        sentCommand.Bic.Should().Be(command.Bic);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionRibCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_rib_id_Should_Call_Query_And_Return_TransactionRib()
    {
        // Arrange
        var ribId = Guid.NewGuid();

        var expected = new TransactionRib
        {
            Id = ribId,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow.AddDays(-3),
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        RecupererTransactionRibParIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererTransactionRibParIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<TransactionRib>, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererTransactionRibParIdQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Transactions/rib/{ribId}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var rib = await response.Content.ReadFromJsonAsync<TransactionRib>(JsonOptions);
        rib.Should().NotBeNull();
        rib!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(ribId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererTransactionRibParIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_rib_id_Should_Bind_ModifierTransactionRibCommand_And_Return_TransactionRib()
    {
        // Arrange
        var ribId = Guid.NewGuid();

        var rib = new TransactionRib
        {
            Id = ribId,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE MODIFIE",
            Domiciliation = "BANQUE MODIFIEE",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow.AddDays(-10),
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var command = new ModifierTransactionRibCommand
        {
            TransactionRib = rib
        };

        ModifierTransactionRibCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionRibCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<TransactionRib>, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionRibCommand)req;
            })
            .ReturnsAsync(rib);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/rib/{ribId}", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<TransactionRib>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(rib);

        sentCommand.Should().NotBeNull();
        sentCommand!.TransactionRib.Should().NotBeNull();
        sentCommand.TransactionRib!.Id.Should().Be(ribId);
        sentCommand.TransactionRib.Titulaire.Should().Be(rib.Titulaire);
        sentCommand.TransactionRib.Domiciliation.Should().Be(rib.Domiciliation);
        sentCommand.TransactionRib.Iban.Should().Be(rib.Iban);
        sentCommand.TransactionRib.Bic.Should().Be(rib.Bic);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionRibCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DELETE_api_Transactions_rib_id_Should_Call_SupprimerTransactionRibCommand_And_Return_TransactionRib()
    {
        // Arrange
        var id = Guid.NewGuid();

        var expected = new TransactionRib
        {
            Id = id,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow.AddDays(-20),
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = true,
            SuppressionDate = DateTimeOffset.UtcNow,
            SuppressionToken = Guid.NewGuid()
        };

        SupprimerTransactionRibCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerTransactionRibCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<TransactionRib>, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerTransactionRibCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.DeleteAsync($"/api/Transactions/rib/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var rib = await response.Content.ReadFromJsonAsync<TransactionRib>(JsonOptions);
        rib.Should().NotBeNull();
        rib!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerTransactionRibCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_rib_filtrer_Should_Call_FiltrerTransactionsRibQuery_And_Return_List()
    {
        // Arrange
        var expected = new List<TransactionRib>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Type = CoordonneesBancairesType.Defaut,
                Titulaire = "TITULAIRE 1",
                Domiciliation = "BANQUE 1",
                Iban = "FR7612345678901234567890185",
                Bic = "ABCDEFGHXXX",
                CreationDate = DateTimeOffset.UtcNow.AddDays(-5),
                ModificationDate = DateTimeOffset.UtcNow,
                EstSupprime = false
            },
            new()
            {
                Id = Guid.NewGuid(),
                Type = CoordonneesBancairesType.Defaut,
                Titulaire = "TITULAIRE 2",
                Domiciliation = "BANQUE 2",
                Iban = "FR7612345678901234567890185",
                Bic = "ABCDEFGHYYZ",
                CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
                ModificationDate = DateTimeOffset.UtcNow,
                EstSupprime = false
            }
        };

        FiltrerTransactionsRibQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsRibQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<TransactionRib>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsRibQuery)req;
            })
            .ReturnsAsync(expected);

        // Pas de paramètres filtrants précis connus → simple appel sans querystring
        var url = "/api/Transactions/rib/filtrer";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var ribs = await response.Content.ReadFromJsonAsync<List<TransactionRib>>(JsonOptions);
        ribs.Should().NotBeNull();
        ribs!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        // On vérifie surtout que le Filtre a bien été construit (même si on ne connaît pas ses propriétés)
        sentQuery!.Filtre.Should().NotBeNull();

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsRibQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
