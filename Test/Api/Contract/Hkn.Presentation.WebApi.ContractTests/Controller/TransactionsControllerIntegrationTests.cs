using FluentAssertions;
using Hkn.Application.Modules.Abonnements.Features.Abonnements;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.ContractTests.Controller;

[TestFixture]
public class TransactionsControllerIntegrationTests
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
        // Pas de VerifyNoOtherCalls ici : certaines surcharges génériques
        // (Send<bool>) sont délicates à vérifier strictement avec Moq.
        // Chaque test vérifie déjà explicitement l'appel attendu.
    }

    #region Helpers

    private static Transaction CreateSampleTransaction(Guid? id = null, Guid? moduleId = null, string? libelle = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new Transaction
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Libelle = libelle ?? "Transaction",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };
    }

    private static TransactionCB CreateSampleTransactionCb(Guid? id = null, Guid? moduleId = null, string? libelle = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new TransactionCB
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Libelle = libelle ?? "Transaction CB",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };
    }

    private static TransactionVirement CreateSampleTransactionVirement(Guid? id = null, Guid? moduleId = null, string? libelle = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new TransactionVirement
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Libelle = libelle ?? "Transaction Virement",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };
    }

    private static TransactionPrelevementCB CreateSampleTransactionPrelevementCb(Guid? id = null, Guid? moduleId = null, string? libelle = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new TransactionPrelevementCB
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Libelle = libelle ?? "Transaction Prélèvement CB",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };
    }

    private static TransactionPrelevementSepa CreateSampleTransactionPrelevementSepa(Guid? id = null, Guid? moduleId = null, string? libelle = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new TransactionPrelevementSepa
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Libelle = libelle ?? "Transaction Prélèvement SEPA",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };
    }

    #endregion

    #region Transactions simples

    [Test]
    public async Task POST_api_Transactions_Should_Bind_Command_And_Return_Transaction()
    {
        // Arrange
        var expected = CreateSampleTransaction();

        CreerTransactionCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerTransactionCommand
        {
            Libelle = "Transaction HTTP",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions", command, JsonOptions);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        transaction.Should().NotBeNull();
        transaction!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Libelle.Should().Be(command.Libelle);
        sentCommand.Montant.Should().Be(command.Montant);
        sentCommand.Devise.Should().Be(command.Devise);
        sentCommand.Mode.Should().Be(command.Mode);
        sentCommand.Type.Should().Be(command.Type);
        sentCommand.Statut.Should().Be(command.Statut);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_id_Should_Call_Query_And_Return_Transaction()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateSampleTransaction(id);

        RecupererTransactionParIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererTransactionParIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererTransactionParIdQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Transactions/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        transaction.Should().NotBeNull();
        transaction!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererTransactionParIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_id_Should_Bind_ModifierTransactionCommand_And_Return_Transaction()
    {
        // Arrange
        var transaction = CreateSampleTransaction();
        var command = new ModifierTransactionCommand
        {
            Transaction = transaction
        };

        ModifierTransactionCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionCommand)req;
            })
            .ReturnsAsync(transaction);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/{transaction.Id}", command, JsonOptions);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(transaction);

        sentCommand.Should().NotBeNull();
        sentCommand!.Transaction.Should().NotBeNull();
        sentCommand.Transaction!.Id.Should().Be(transaction.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DELETE_api_Transactions_id_Should_Call_SupprimerTransactionCommand_And_Return_Transaction()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateSampleTransaction(id);

        SupprimerTransactionCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerTransactionCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerTransactionCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.DeleteAsync($"/api/Transactions/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        transaction.Should().NotBeNull();
        transaction!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_id_Annuler_Should_Call_AnnulerTransactionCommand_And_Return_Transaction()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateSampleTransaction(id);

        AnnulerTransactionCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AnnulerTransactionCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (AnnulerTransactionCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Transactions/{id}/Annuler", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        transaction.Should().NotBeNull();
        transaction!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<AnnulerTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_id_Valider_Should_Call_ValiderTransactionCommand_And_Return_Transaction()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateSampleTransaction(id);

        ValiderTransactionCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ValiderTransactionCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ValiderTransactionCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Transactions/{id}/Valider", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var transaction = await response.Content.ReadFromJsonAsync<Transaction>(JsonOptions);
        transaction.Should().NotBeNull();
        transaction!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ValiderTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_filtrer_Should_Bind_TransactionFiltre_From_Query_And_Return_List()
    {
        // Arrange
        var expected = new List<Transaction>
        {
            CreateSampleTransaction()
        };

        FiltrerTransactionsQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/filtrer?Statut=Attente";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<Transaction>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(TransactionStatut.Attente);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions CB

    [Test]
    public async Task POST_api_Transactions_transaction_cb_Should_Bind_Command_And_Return_TransactionCB()
    {
        // Arrange
        var expected = CreateSampleTransactionCb();

        CreerTransactionCBCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionCBCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionCBCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerTransactionCBCommand
        {
            Libelle = "CB HTTP",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-cb", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionCB>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Montant.Should().Be(command.Montant);
        sentCommand.Libelle.Should().Be(command.Libelle);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionCBCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_transaction_cb_id_Should_Bind_Command_And_Return_TransactionCB()
    {
        // Arrange
        var tx = CreateSampleTransactionCb();
        var command = new ModifierTransactionCBCommand
        {
            Transaction = tx
        };

        ModifierTransactionCBCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionCBCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionCBCommand)req;
            })
            .ReturnsAsync(tx);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/transaction-cb/{tx.Id}", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionCB>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(tx);

        sentCommand.Should().NotBeNull();
        sentCommand!.Transaction.Should().NotBeNull();
        sentCommand.Transaction!.Id.Should().Be(tx.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionCBCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_cb_filtrer_Should_Bind_TransactionCBFiltre_From_Query_And_Return_List()
    {
        // Arrange
        var expected = new List<TransactionCB> { CreateSampleTransactionCb() };

        FiltrerTransactionsCBQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsCBQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsCBQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/transaction-cb/filtrer?Statut=Attente";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<TransactionCB>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(TransactionStatut.Attente);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsCBQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_cb_verifier_transactions_cb_Should_Bind_Command_And_Return_List()
    {
        // Arrange
        var expected = new List<Transaction> { CreateSampleTransaction() };

        VerifierPuisMAJTransactionsCBCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<VerifierPuisMAJTransactionsCBCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (VerifierPuisMAJTransactionsCBCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync("/api/Transactions/transaction-cb/verifier-transactions-cb");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<Transaction>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<VerifierPuisMAJTransactionsCBCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Virement

    [Test]
    public async Task POST_api_Transactions_transaction_virement_Should_Bind_Command_And_Return_TransactionVirement()
    {
        // Arrange
        var expected = CreateSampleTransactionVirement();

        CreerTransactionVirementCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionVirementCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionVirementCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerTransactionVirementCommand
        {
            Libelle = "Virement HTTP",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-virement", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionVirement>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Libelle.Should().Be(command.Libelle);
        sentCommand.Montant.Should().Be(command.Montant);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionVirementCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_transaction_virement_id_Should_Bind_Command_And_Return_TransactionVirement()
    {
        // Arrange
        var tx = CreateSampleTransactionVirement();
        var command = new ModifierTransactionVirementCommand
        {
            Transaction = tx
        };

        ModifierTransactionVirementCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionVirementCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionVirementCommand)req;
            })
            .ReturnsAsync(tx);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/transaction-virement/{tx.Id}", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionVirement>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(tx);

        sentCommand.Should().NotBeNull();
        sentCommand!.Transaction.Should().NotBeNull();
        sentCommand.Transaction!.Id.Should().Be(tx.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionVirementCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_virement_filtrer_Should_Bind_Filtre_And_Return_List()
    {
        // Arrange
        var expected = new List<TransactionVirement> { CreateSampleTransactionVirement() };

        FiltrerTransactionsVirementQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsVirementQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsVirementQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/transaction-virement/filtrer";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<TransactionVirement>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsVirementQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_transaction_virement_generer_xml_Should_Bind_Command_And_Return_Bool()
    {
        // Arrange
        GenererXmlVirementsEnAttenteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GenererXmlVirementsEnAttenteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (GenererXmlVirementsEnAttenteCommand)req;
            })
            .ReturnsAsync(true);

        var command = new GenererXmlVirementsEnAttenteCommand();

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-virement/generer-xml", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<bool>(JsonOptions);
        result.Should().BeTrue();

        sentCommand.Should().NotBeNull();

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<GenererXmlVirementsEnAttenteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Prélèvement CB + Abonnements

    [Test]
    public async Task POST_api_Transactions_transaction_prelevement_cb_Should_Bind_Command_And_Return_TransactionPrelevementCB()
    {
        // Arrange
        var expected = CreateSampleTransactionPrelevementCb();

        CreerTransactionPrelevementCBCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionPrelevementCBCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionPrelevementCBCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerTransactionPrelevementCBCommand
        {
            Libelle = "Prélèvement CB HTTP",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Statut = TransactionStatut.Attente,
            HokenRibId = Guid.NewGuid(),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            ClientEmail = "client@test.com"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-prelevement-cb", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionPrelevementCB>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Libelle.Should().Be(command.Libelle);
        sentCommand.Montant.Should().Be(command.Montant);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionPrelevementCBCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_transaction_prelevement_cb_id_Should_Bind_Command_And_Return_TransactionPrelevementCB()
    {
        // Arrange
        var tx = CreateSampleTransactionPrelevementCb();
        var command = new ModifierTransactionPrelevementCBCommand
        {
            Transaction = tx
        };

        ModifierTransactionPrelevementCBCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionPrelevementCBCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionPrelevementCBCommand)req;
            })
            .ReturnsAsync(tx);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/transaction-prelevement-cb/{tx.Id}", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionPrelevementCB>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(tx);

        sentCommand.Should().NotBeNull();
        sentCommand!.Transaction.Should().NotBeNull();
        sentCommand.Transaction!.Id.Should().Be(tx.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionPrelevementCBCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_prelevement_cb_filtrer_Should_Bind_Filtre_And_Return_List()
    {
        // Arrange
        var expected = new List<TransactionPrelevementCB> { CreateSampleTransactionPrelevementCb() };

        FiltrerTransactionsPrelevementCBQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsPrelevementCBQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsPrelevementCBQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/transaction-prelevement-cb/filtrer?Statut=Attente";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<TransactionPrelevementCB>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(TransactionStatut.Attente);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsPrelevementCBQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_abonnement_premier_paiement_Should_Bind_Command_And_Return_TransactionPrelevementCB()
    {
        // Arrange
        var expected = CreateSampleTransactionPrelevementCb();

        CreerAbonnementPremierPaiementCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerAbonnementPremierPaiementCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerAbonnementPremierPaiementCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerAbonnementPremierPaiementCommand
        {
            Devise = TransactionDevise.Euro,
            Libelle = "Premier paiement",
            Statut = TransactionStatut.Attente,
            ClientEmail = "client@test.com"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/abonnement/premier-paiement", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionPrelevementCB>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.ClientEmail.Should().Be(command.ClientEmail);
        sentCommand.Libelle.Should().Be(command.Libelle);
        sentCommand.Devise.Should().Be(command.Devise);
        sentCommand.Statut.Should().Be(command.Statut);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerAbonnementPremierPaiementCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_transaction_prelevement_cb_id_abonnement_Should_Build_Command_With_TransactionId_And_Return_Abonnement()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 10
        };

        CreerAbonnementPaiementRecurrentCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerAbonnementPaiementRecurrentCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerAbonnementPaiementRecurrentCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Transactions/transaction-prelevement-cb/{id}/abonnement", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var abo = await response.Content.ReadFromJsonAsync<Abonnement>(JsonOptions);
        abo.Should().NotBeNull();
        abo!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.TransactionId.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerAbonnementPaiementRecurrentCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_abonnement_Should_Bind_ModifierAbonnementCommand_And_Return_Abonnement()
    {
        // Arrange
        var abo = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 15
        };

        var command = new ModifierAbonnementCommand
        {
            Abonnement = abo
        };

        ModifierAbonnementCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierAbonnementCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierAbonnementCommand)req;
            })
            .ReturnsAsync(abo);

        // Act
        var response = await _client.PutAsJsonAsync("/api/Transactions/abonnement", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Abonnement>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(abo);

        sentCommand.Should().NotBeNull();
        sentCommand!.Abonnement.Should().NotBeNull();
        sentCommand.Abonnement!.Id.Should().Be(abo.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierAbonnementCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_abonnement_id_Annuler_Should_Build_Command_And_Return_Abonnement()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Abonnement
        {
            Id = id,
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 15
        };

        AnnulerAbonnementCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AnnulerAbonnementCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (AnnulerAbonnementCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Transactions/abonnement/{id}/Annuler", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Abonnement>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<AnnulerAbonnementCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_prelevement_cb_cb_infos_Should_Bind_RecupererCBInfosQuery_From_Query_And_Return_CBInfos()
    {
        // Arrange
        var expected = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS-123",
            Pan = "****1234",
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddYears(2),
            EstActif = true
        };

        RecupererCBInfosQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererCBInfosQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererCBInfosQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/transaction-prelevement-cb/cb-infos?Alias=ALIAS-123";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var infos = await response.Content.ReadFromJsonAsync<CBInfos>(JsonOptions);
        infos.Should().NotBeNull();
        infos!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Alias.Should().Be("ALIAS-123");

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererCBInfosQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Prélèvement SEPA

    [Test]
    public async Task POST_api_Transactions_transaction_prelevement_sepa_Should_Bind_Command_And_Return_TransactionPrelevementSepa()
    {
        // Arrange
        var expected = CreateSampleTransactionPrelevementSepa();

        CreerTransactionPrelevementSepaCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionPrelevementSepaCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerTransactionPrelevementSepaCommand)req;
            })
            .ReturnsAsync(expected);

        var command = new CreerTransactionPrelevementSepaCommand
        {
            Libelle = "Prélèvement SEPA HTTP",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = Guid.NewGuid(),
            MandatId = Guid.NewGuid(),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-prelevement-sepa", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionPrelevementSepa>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Libelle.Should().Be(command.Libelle);
        sentCommand.Montant.Should().Be(command.Montant);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionPrelevementSepaCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Transactions_transaction_prelevement_sepa_id_Should_Bind_Command_And_Return_TransactionPrelevementSepa()
    {
        // Arrange
        var tx = CreateSampleTransactionPrelevementSepa();
        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = tx
        };

        ModifierTransactionPrelevementSepaCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierTransactionPrelevementSepaCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierTransactionPrelevementSepaCommand)req;
            })
            .ReturnsAsync(tx);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Transactions/transaction-prelevement-sepa/{tx.Id}", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<TransactionPrelevementSepa>(JsonOptions);
        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(tx);

        sentCommand.Should().NotBeNull();
        sentCommand!.Transaction.Should().NotBeNull();
        sentCommand.Transaction!.Id.Should().Be(tx.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierTransactionPrelevementSepaCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Transactions_transaction_prelevement_sepa_filtrer_Should_Bind_Filtre_And_Return_List()
    {
        // Arrange
        var expected = new List<TransactionPrelevementSepa> { CreateSampleTransactionPrelevementSepa() };

        FiltrerTransactionsPrelevementSepaQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerTransactionsPrelevementSepaQuery>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerTransactionsPrelevementSepaQuery)req;
            })
            .ReturnsAsync(expected);

        var url = "/api/Transactions/transaction-prelevement-sepa/filtrer?Statut=Attente";

        // Act
        var response = await _client.GetAsync(url);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await response.Content.ReadFromJsonAsync<List<TransactionPrelevementSepa>>(JsonOptions);
        list.Should().NotBeNull();
        list!.Should().BeEquivalentTo(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(TransactionStatut.Attente);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerTransactionsPrelevementSepaQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Transactions_transaction_prelevement_sepa_generer_xml_Should_Bind_Command_And_Return_Bool()
    {
        // Arrange
        GenererXmlPrelevementsEnAttenteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GenererXmlPrelevementsEnAttenteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<object, CancellationToken>((req, _) =>
            {
                sentCommand = (GenererXmlPrelevementsEnAttenteCommand)req;
            })
            .ReturnsAsync(true);

        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            HokenIban = "FR76XXXXXXXXXXXXXXXXXXXXXXX",
            ICS = "FRXXZZZ123456"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Transactions/transaction-prelevement-sepa/generer-xml", command, JsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<bool>(JsonOptions);
        result.Should().BeTrue();

        sentCommand.Should().NotBeNull();
        sentCommand!.HokenIban.Should().Be(command.HokenIban);
        sentCommand.ICS.Should().Be(command.ICS);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<GenererXmlPrelevementsEnAttenteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}
