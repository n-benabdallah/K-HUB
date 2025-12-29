using FluentAssertions;
using Hkn.Application.Modules.Abonnements.Features.Abonnements;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Module.Transactions.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class TransactionsControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private TransactionsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new TransactionsController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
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
            PrelevementDate = now.Date.AddDays(5)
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
            PrelevementDate = now.Date.AddDays(5)
        };
    }

    #endregion

    #region Transactions simples

    [Test]
    public async Task CreerTransaction_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var created = CreateSampleTransaction();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerTransactionCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTransaction(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerTransactionCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererTransactionId_Should_Send_Query_With_Id_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransaction(id);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererTransactionParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.RecupererTransactionId(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererTransactionParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransaction_Should_Send_Command_When_Id_Matches()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransaction(id);
        var command = new ModifierTransactionCommand
        {
            Transaction = transaction
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ModifierTransaction(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierTransaction_Should_Throw_When_Id_Differs_From_Body()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();

        var transaction = CreateSampleTransaction(bodyId);
        var command = new ModifierTransactionCommand
        {
            Transaction = transaction
        };

        // Act
        var act = async () => await _controller.ModifierTransaction(routeId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex!.Message.Should().Be("Vous devez indiquer l'id de la transaction à modifier");
    }

    [Test]
    public async Task AnnulerTransaction_Should_Send_Command_With_Id_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransaction(id);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<AnnulerTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.AnnulerTransaction(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<AnnulerTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ValiderTransaction_Should_Send_Command_With_Id_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransaction(id);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ValiderTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ValiderTransaction(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ValiderTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerTransaction_Should_Send_Command_With_Id_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransaction(id);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.SupprimerTransaction(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerTransactionCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerTransactions_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionFiltre
        {
            Statut = TransactionStatut.Attente
        };

        var expected = new List<Transaction>
        {
            CreateSampleTransaction()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactions(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions CB

    [Test]
    public async Task CreerTransactionCB_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var created = CreateSampleTransactionCb();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerTransactionCBCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTransactionCB(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerTransactionCBCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransactionCB_Should_Send_Command_When_Id_Matches()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransactionCb(id);
        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ModifierTransactionCB(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierTransactionCB_Should_Throw_When_Id_Differs_From_Body()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();

        var transaction = CreateSampleTransactionCb(bodyId);
        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        // Act
        var act = async () => await _controller.ModifierTransactionCB(routeId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex!.Message.Should().Be("Vous devez indiquer l'id de la transaction à modifier");
    }

    [Test]
    public async Task VerifierPuisMAJTransactionsCB_Should_Send_Command_And_Return_List()
    {
        // Arrange
        var expected = new List<Transaction>
        {
            CreateSampleTransaction()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<VerifierPuisMAJTransactionsCBCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.VerifierPuisMAJTransactionsCB(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<VerifierPuisMAJTransactionsCBCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerTransactionsCB_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionCBFiltre
        {
            Statut = TransactionStatut.Attente
        };

        var expected = new List<TransactionCB>
        {
            CreateSampleTransactionCb()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsCBQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactionsCB(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsCBQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Virement

    [Test]
    public async Task CreerTransactionVirement_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var created = CreateSampleTransactionVirement();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerTransactionVirementCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTransactionVirement(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerTransactionVirementCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransactionVirement_Should_Send_Command_When_Id_Matches()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransactionVirement(id);
        var command = new ModifierTransactionVirementCommand
        {
            Transaction = transaction
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ModifierTransactionVirement(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierTransactionVirement_Should_Throw_When_Id_Differs_From_Body()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();

        var transaction = CreateSampleTransactionVirement(bodyId);
        var command = new ModifierTransactionVirementCommand
        {
            Transaction = transaction
        };

        // Act
        var act = async () => await _controller.ModifierTransactionVirement(routeId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex!.Message.Should().Be("Vous devez indiquer l'id de la transaction à modifier");
    }

    [Test]
    public async Task FiltrerTransactionsVirement_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre();

        var expected = new List<TransactionVirement>
        {
            CreateSampleTransactionVirement()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsVirementQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactionsVirement(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsVirementQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GenererXmlVirementsEnAttente_Should_Send_Command_And_Return_Bool()
    {
        // Arrange
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<GenererXmlVirementsEnAttenteCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.GenererXmlVirementsEnAttente(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(true);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<GenererXmlVirementsEnAttenteCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Prélèvement CB + Abonnements

    [Test]
    public async Task CreerTransactionPrelevementCB_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var created = CreateSampleTransactionPrelevementCb();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerTransactionPrelevementCBCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTransactionPrelevementCB(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerTransactionPrelevementCBCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransactionPrelevementCB_Should_Send_Command_When_Id_Matches()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransactionPrelevementCb(id);
        var command = new ModifierTransactionPrelevementCBCommand
        {
            Transaction = transaction
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ModifierTransactionPrelevementCB(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierTransactionPrelevementCB_Should_Throw_When_Id_Differs_From_Body()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();

        var transaction = CreateSampleTransactionPrelevementCb(bodyId);
        var command = new ModifierTransactionPrelevementCBCommand
        {
            Transaction = transaction
        };

        // Act
        var act = async () => await _controller.ModifierTransactionPrelevementCB(routeId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex!.Message.Should().Be("Vous devez indiquer l'id de la transaction à modifier");
    }

    [Test]
    public async Task FiltrerTransactionsPrelevementCB_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre();

        var expected = new List<TransactionPrelevementCB>
        {
            CreateSampleTransactionPrelevementCb()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsPrelevementCBQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactionsPrelevementCB(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsPrelevementCBQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreerAbonnementPremierPaiement_Should_Send_Command_And_Return_TransactionPrelevementCB()
    {
        // Arrange
        var created = CreateSampleTransactionPrelevementCb();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerAbonnementPremierPaiementCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerAbonnementPremierPaiement(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerAbonnementPremierPaiementCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreerAbonnementPaiementRecurrent_Should_Build_Command_With_TransactionId_And_Return_Abonnement()
    {
        // Arrange
        var id = Guid.NewGuid();

        var abo = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 15
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<CreerAbonnementPaiementRecurrentCommand>(c => c.TransactionId == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(abo);

        // Act
        var result = await _controller.CreerAbonnementPaiementRecurrent(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(abo);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<CreerAbonnementPaiementRecurrentCommand>(c => c.TransactionId == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierAbonnement_Should_Send_Command_And_Return_Abonnement()
    {
        // Arrange
        var abo = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 10
        };

        var command = new ModifierAbonnementCommand
        {
            Abonnement = abo
        };

        _mediatorMock
            .Setup(m => m.Send(
                command,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(abo);

        // Act
        var result = await _controller.ModifierAbonnement(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(abo);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task AnnulerAbonnement_Should_Send_Command_With_Id_And_Return_Abonnement()
    {
        // Arrange
        var id = Guid.NewGuid();

        var abo = new Abonnement
        {
            Id = id,
            MontantRecurrent = 100000,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddMonths(6),
            PrelevementJour = 10
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<AnnulerAbonnementCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(abo);

        // Act
        var result = await _controller.AnnulerAbonnement(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(abo);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<AnnulerAbonnementCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetCBInfos_Should_Send_Query_And_Return_CBInfos()
    {
        // Arrange
        var cbInfos = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS",
            Pan = "****1234",
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddYears(2),
            EstActif = true
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<RecupererCBInfosQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cbInfos);

        // Act
        var result = await _controller.GetCBInfos(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(cbInfos);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<RecupererCBInfosQuery>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Transactions Prélèvement SEPA

    [Test]
    public async Task CreerTransactionPrelevementSepa_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var created = CreateSampleTransactionPrelevementSepa();

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerTransactionPrelevementSepaCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTransactionPrelevementSepa(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<CreerTransactionPrelevementSepaCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransactionPrelevementSepa_Should_Send_Command_When_Id_Matches()
    {
        // Arrange
        var id = Guid.NewGuid();
        var transaction = CreateSampleTransactionPrelevementSepa(id);
        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = transaction
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _controller.ModifierTransactionPrelevementSepa(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(transaction);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierTransactionPrelevementSepa_Should_Throw_When_Id_Differs_From_Body()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();

        var transaction = CreateSampleTransactionPrelevementSepa(bodyId);
        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = transaction
        };

        // Act
        var act = async () => await _controller.ModifierTransactionPrelevementSepa(routeId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex!.Message.Should().Be("Vous devez indiquer l'id de la transaction à modifier");
    }

    [Test]
    public async Task FiltrerTransactionsPrelevementSepa_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionPrelevementSepaFiltre();

        var expected = new List<TransactionPrelevementSepa>
        {
            CreateSampleTransactionPrelevementSepa()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsPrelevementSepaQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactionsPrelevementSepa(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsPrelevementSepaQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GenererXmlPrelevementsEnAttente_Should_Send_Command_And_Return_Bool()
    {
        // Arrange
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<GenererXmlPrelevementsEnAttenteCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.GenererXmlPrelevementsEnAttente(null!);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(true);

        _mediatorMock.Verify(
            m => m.Send(
                It.IsAny<GenererXmlPrelevementsEnAttenteCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}
