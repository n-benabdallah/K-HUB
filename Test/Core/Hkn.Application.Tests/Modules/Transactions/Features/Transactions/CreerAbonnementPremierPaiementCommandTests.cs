using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.Tests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerAbonnementPremierPaiementCommandTests
{
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IDbContextTransaction> _transactionMock = null!;

    private IRequestHandler<CreerAbonnementPremierPaiementCommand, TransactionPrelevementCB> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _contextMock = new Mock<IHokenDbContext>();
        _mediatorMock = new Mock<IMediator>();
        _mapperMock = new Mock<IMapper>();
        _transactionMock = new Mock<IDbContextTransaction>();

        // Simule DatabaseFacade.BeginTransactionAsync(...)
        var options = new DbContextOptionsBuilder<TestDbContext>().Options;
        var dbContext = new TestDbContext(options);
        var databaseFacade = new TestDatabaseFacade(dbContext, _transactionMock.Object);

        _contextMock
            .Setup(c => c.DatabaseFacade)
            .Returns(databaseFacade);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Instanciation du Handler privé via réflexion
        Type handlerType = typeof(CreerAbonnementPremierPaiementCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic)!;

        _handler = (IRequestHandler<CreerAbonnementPremierPaiementCommand, TransactionPrelevementCB>)Activator.CreateInstance(
            handlerType,
            _contextMock.Object,
            _mediatorMock.Object,
            _mapperMock.Object
        )!;
    }

    [Test]
    public async Task Handle_Should_Create_Abonnement_And_TransactionPrelevementCB_Save_And_Commit()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;

        var command = new CreerAbonnementPremierPaiementCommand
        {
            // Abonnement
            MontantInitial = 100f,
            MontantRecurrent = 50f,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now.AddMonths(6),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,

            // Transaction (required dans la commande)
            Statut = TransactionStatut.Attente,
            Devise = TransactionDevise.Euro,
            Libelle = "Abonnement + premier paiement",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            PrelevementDate = DateTimeOffset.Now.AddDays(2),
            ClientEmail = "client@test.local"
        };

        // Commande d'abonnement mappée
        var abonnementCommand = new CreerAbonnementCommand
        {
            MontantInitial = command.MontantInitial,
            MontantRecurrent = command.MontantRecurrent,
            DebutDate = command.DebutDate,
            FinDate = command.FinDate,
            Frequence = command.Frequence,
            PrelevementJour = command.PrelevementJour
        };

        // Abonnement renvoyé par la première commande
        var abonnement = new Abonnement
        {
            // Champs de base "required" (pattern de tes modèles Application)
            Id = Guid.NewGuid(),

            // Champs fonctionnels (on sur-alimente pour être tranquille)
            MontantInitial = command.MontantInitial,
            MontantRecurrent = command.MontantRecurrent,
            DebutDate = command.DebutDate,
            FinDate = command.FinDate,
            Frequence = command.Frequence,
            PrelevementJour = command.PrelevementJour
        };

        // Commande de création de transaction prélèvement CB mappée
        var transactionPrelevementCBCommandMapped = new CreerTransactionPrelevementCBCommand
        {
            // Champs transactionnels "required" (pattern Transaction / TransactionPrelevementCB)
            Montant = command.MontantInitial,
            Statut = command.Statut,
            Devise = command.Devise,
            Libelle = command.Libelle,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            PrelevementDate = command.PrelevementDate ?? DateTimeOffset.Now.AddDays(2),
            ClientEmail = command.ClientEmail,

            // AbonnementId sera écrasé dans le handler
            AbonnementId = Guid.Empty
        };

        // Résultat final : TransactionPrelevementCB
        var transactionPrelevementCBResult = new TransactionPrelevementCB
        {
            // Champs de base "required"
            Id = Guid.NewGuid(),
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            // Champs transactionnels
            Statut = command.Statut,
            Devise = command.Devise,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            PrelevementDate = command.PrelevementDate ?? DateTimeOffset.Now.AddDays(2),
            AbonnementId = abonnement.Id
        };

        _mapperMock
            .Setup(m => m.Map<CreerAbonnementCommand>(command))
            .Returns(abonnementCommand);

        _mediatorMock
            .Setup(m => m.Send(abonnementCommand, cancellationToken))
            .ReturnsAsync(abonnement);

        _mapperMock
            .Setup(m => m.Map<CreerTransactionPrelevementCBCommand>(command))
            .Returns(transactionPrelevementCBCommandMapped);

        CreerTransactionPrelevementCBCommand? sentTransCommand = null;

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<CreerTransactionPrelevementCBCommand>(),
                cancellationToken))
            .Callback<IRequest<TransactionPrelevementCB>, CancellationToken>((req, ct) =>
            {
                sentTransCommand = (CreerTransactionPrelevementCBCommand)req;
            })
            .ReturnsAsync(transactionPrelevementCBResult);

        // Act
        TransactionPrelevementCB result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(transactionPrelevementCBResult));

        // Vérifie le mapping + send de la commande d'abonnement
        _mapperMock.Verify(m =>
                m.Map<CreerAbonnementCommand>(command),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(abonnementCommand, cancellationToken),
            Times.Once);

        // Vérifie le mapping + send de la commande de transaction prélèvement CB
        _mapperMock.Verify(m =>
                m.Map<CreerTransactionPrelevementCBCommand>(command),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(It.IsAny<CreerTransactionPrelevementCBCommand>(), cancellationToken),
            Times.Once);

        Assert.That(sentTransCommand, Is.Not.Null);
        Assert.That(sentTransCommand!.AbonnementId, Is.EqualTo(abonnement.Id));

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
    public void Handle_When_Abonnement_Creation_Fails_Should_Rollback_And_Throw()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;

        var command = new CreerAbonnementPremierPaiementCommand
        {
            MontantInitial = 100f,
            MontantRecurrent = 50f,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now.AddMonths(6),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            Statut = TransactionStatut.Attente,
            Devise = TransactionDevise.Euro,
            Libelle = "Abonnement + premier paiement",
            HokenRibId = Guid.NewGuid(),
            ClientEmail = "client@test.local"
        };

        var abonnementCommand = new CreerAbonnementCommand
        {
            MontantInitial = command.MontantInitial,
            MontantRecurrent = command.MontantRecurrent,
            DebutDate = command.DebutDate,
            FinDate = command.FinDate,
            Frequence = command.Frequence,
            PrelevementJour = command.PrelevementJour
        };

        _mapperMock
            .Setup(m => m.Map<CreerAbonnementCommand>(command))
            .Returns(abonnementCommand);

        var innerException = new InvalidOperationException("boom");

        _mediatorMock
            .Setup(m => m.Send(abonnementCommand, cancellationToken))
            .ThrowsAsync(innerException);

        // Act
        var ex = Assert.ThrowsAsync<Exception>(async () =>
            await _handler.Handle(command, cancellationToken));

        // Assert
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("boom"));

        // Rollback appelé, pas de commit
        _transactionMock.Verify(t =>
                t.RollbackAsync(cancellationToken),
            Times.Once);

        _transactionMock.Verify(t =>
                t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        // Pas de SaveChanges
        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        // On ne va jamais jusqu’à la commande de création de transaction
        _mapperMock.Verify(m =>
                m.Map<CreerTransactionPrelevementCBCommand>(It.IsAny<CreerAbonnementPremierPaiementCommand>()),
            Times.Never);

        _mediatorMock.Verify(m =>
                m.Send(It.IsAny<CreerTransactionPrelevementCBCommand>(), It.IsAny<CancellationToken>()),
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
