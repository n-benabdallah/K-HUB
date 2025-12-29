using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using System.Reflection;
using Enums = Hkn.Application.Modules.Transactions.Enums;

namespace Hkn.Application.IntegrationTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class AnnulerTransactionCommandTests
{
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<IDbContextTransaction> _transactionMock = null!;

    private IRequestHandler<AnnulerTransactionCommand, Transaction> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _abonnementsServiceMock = new Mock<IAbonnementsService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mediatorMock = new Mock<IMediator>();
        _transactionMock = new Mock<IDbContextTransaction>();

        // Simule DatabaseFacade.BeginTransactionAsync(...)
        var options = new DbContextOptionsBuilder<TestDbContext>().Options;
        var dbContext = new TestDbContext(options);
        var databaseFacade = new TestDatabaseFacade(dbContext, _transactionMock.Object);

        _contextMock
            .Setup(c => c.DatabaseFacade)
            .Returns(databaseFacade);

        // SaveChangesAsync renvoie 1 par défaut (tests "succès")
        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Instanciation du Handler privé par réflexion
        Type handlerType = typeof(AnnulerTransactionCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic)!;

        _handler = (IRequestHandler<AnnulerTransactionCommand, Transaction>)Activator.CreateInstance(
            handlerType,
            _transactionsServiceMock.Object,
            _abonnementsServiceMock.Object,
            _contextMock.Object,
            _mediatorMock.Object
        )!;
    }

    [Test]
    public async Task Handle_ModeCB_Should_UpdateTransaction_CancelCB_CleanQuittances_Commit()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var quittanceId = Guid.NewGuid();
        var cancellationToken = new CancellationTokenSource().Token;

        var existingTransaction = new Transaction
        {
            Id = transactionId,
            Mode = Enums.TransactionMode.CB,
            Libelle = "transaction",
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        }; 

        var updatedTransaction = existingTransaction; // on réutilise la même instance

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(transactionId, cancellationToken))
            .ReturnsAsync(existingTransaction);

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.Is<Transaction>(t => t == existingTransaction && t.Statut == Enums.TransactionStatut.Annule),
                cancellationToken))
            .ReturnsAsync(updatedTransaction);

        _transactionsServiceMock
            .Setup(s => s.CancelTransactionCBAsync(transactionId, cancellationToken))
            .ReturnsAsync(new TransactionCB
            {
                Id = transactionId,
                Libelle = "CB test",
                CreationDate = DateTime.UtcNow,
                ModificationDate = DateTime.UtcNow,
                EstSupprime = false
            });

        // 1ère requête : filtrer par TransactionId
        var qtByTrans1 = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            QuittanceId = quittanceId,
            AffectationDate = DateTime.UtcNow
        };

        var qtByTrans2 = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            QuittanceId = null,
            AffectationDate = DateTime.UtcNow
        };

        var qtListeByTransId = new List<Quittance_Transaction> { qtByTrans1, qtByTrans2 };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                    q.Filtre.TransactionId == transactionId &&
                    q.Filtre.QuittanceId == null),
                cancellationToken))
            .ReturnsAsync(qtListeByTransId);

        // 2ème requête : filtrer par QuittanceId
        var qtByQuitt = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            QuittanceId = quittanceId,
            AffectationDate = DateTime.UtcNow
        };

        var qtListeByQuittId = new List<Quittance_Transaction> { qtByQuitt };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                    q.Filtre.TransactionId == null &&
                    q.Filtre.QuittanceId == quittanceId),
                cancellationToken))
            .ReturnsAsync(qtListeByQuittId);

        // ModifierQuittance_Transaction : on vérifie bien que QuittanceId et AffectationDate sont remis à null
        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ModifierQuittance_TransactionCommand>(cmd =>
                    cmd.Quittance_Transaction.QuittanceId == null &&
                    cmd.Quittance_Transaction.AffectationDate == null),
                cancellationToken))
            .ReturnsAsync(new Quittance_Transaction());

        // SupprimerQuittance_Transaction : on renvoie n'importe quoi, le retour n'est pas utilisé
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<SupprimerQuittance_TransactionCommand>(),
                cancellationToken))
            .ReturnsAsync(new Quittance_Transaction());

        var command = new AnnulerTransactionCommand
        {
            Id = transactionId
        };

        // Act
        Transaction result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedTransaction));

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionByIdAsync(transactionId, cancellationToken),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(
                    It.Is<Transaction>(t => t == existingTransaction && t.Statut == Enums.TransactionStatut.Annule),
                    cancellationToken),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionCBAsync(transactionId, cancellationToken),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionPrelevementCBByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionPrelevementCBAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.CommitAsync(cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Handle_ModePrelevementCB_WithNoAbonnement_Should_CancelPrelevementCB()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var cancellationToken = new CancellationTokenSource().Token;

        var existingTransaction = new Transaction
        {
            Id = transactionId,
            Mode = Enums.TransactionMode.PrelevementCB,
            Libelle = "Test",
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false
        };
        var updatedTransaction = existingTransaction;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(transactionId, cancellationToken))
            .ReturnsAsync(existingTransaction);

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.Is<Transaction>(t => t == existingTransaction && t.Statut == Enums.TransactionStatut.Annule),
                cancellationToken))
            .ReturnsAsync(updatedTransaction);

        var prelevementDto = new TransactionPrelevementCB
        {
            Id = transactionId,
            AbonnementId = null,
            Libelle = "Test",
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false
        };

        _transactionsServiceMock
            .Setup(s => s.GetTransactionPrelevementCBByIdAsync(transactionId, cancellationToken))
            .ReturnsAsync(prelevementDto);

        _transactionsServiceMock
            .Setup(s => s.CancelTransactionPrelevementCBAsync(transactionId, cancellationToken))
            .ReturnsAsync(new TransactionPrelevementCB
            {
                Id = transactionId,
                Libelle = "CB test",
                CreationDate = DateTime.UtcNow,
                ModificationDate = DateTime.UtcNow,
                EstSupprime = false
            });

        // On peut simplifier la partie quittances pour ce test,
        // on ne vise que le branchement PrelevementCB.
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<FiltrerQuittances_TransactionsQuery>(),
                cancellationToken))
            .ReturnsAsync(new List<Quittance_Transaction>());

        var command = new AnnulerTransactionCommand
        {
            Id = transactionId
        };

        // Act
        Transaction result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedTransaction));

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionCBAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionPrelevementCBByIdAsync(transactionId, cancellationToken),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionPrelevementCBAsync(transactionId, cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.CommitAsync(cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.RollbackAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public void Handle_WhenExceptionOccurs_Should_Rollback_And_Throw()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var cancellationToken = new CancellationTokenSource().Token;

        var innerException = new InvalidOperationException("boom");

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(transactionId, cancellationToken))
            .ThrowsAsync(innerException);

        var command = new AnnulerTransactionCommand
        {
            Id = transactionId
        };

        // Act
        var ex = Assert.ThrowsAsync<Exception>(async () =>
            await _handler.Handle(command, cancellationToken));

        // Assert
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("boom")); // wrap de l'exception d'origine

        _transactionMock.Verify(t =>
                t.RollbackAsync(cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ------ Classes de support pour simuler DatabaseFacade.BeginTransactionAsync ------

    private class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options)
            : base(options)
        {
        }
    }

    private class TestDatabaseFacade : DatabaseFacade
    {
        private readonly IDbContextTransaction _transaction;

        public TestDatabaseFacade(DbContext context, IDbContextTransaction transaction)
            : base(context)
        {
            _transaction = transaction;
        }

        public override Task<IDbContextTransaction> BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_transaction);
        }
    }
}
