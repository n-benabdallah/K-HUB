using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.Tests.Modules.Transactions.Features.Transactions
{
    [TestFixture]
    public class CreerAbonnementPaiementRecurrentCommandTests
    {
        private Mock<IHokenDbContext> _contextMock = null!;
        private Mock<IMapper> _mapperMock = null!;
        private Mock<IMediator> _mediatorMock = null!;
        private Mock<IDbContextTransaction> _transactionMock = null!;

        private IRequestHandler<CreerAbonnementPaiementRecurrentCommand, Abonnement> _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _contextMock = new Mock<IHokenDbContext>();
            _mapperMock = new Mock<IMapper>();
            _mediatorMock = new Mock<IMediator>();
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
            Type handlerType = typeof(CreerAbonnementPaiementRecurrentCommand)
                .GetNestedType("Handler", BindingFlags.NonPublic)!;

            _handler = (IRequestHandler<CreerAbonnementPaiementRecurrentCommand, Abonnement>)Activator.CreateInstance(
                handlerType,
                _contextMock.Object,
                _mapperMock.Object,
                _mediatorMock.Object
            )!;
        }

        [Test]
        public async Task Handle_Should_Map_Commands_Send_Them_Save_And_Commit()
        {
            // Arrange
            var cancellationToken = new CancellationTokenSource().Token;

            var command = new CreerAbonnementPaiementRecurrentCommand
            {
                TransactionId = Guid.NewGuid()
            };

            var majCommand = new RenseignerAbonnementCBInfosCommand
            {
                // Complète si besoin, pas nécessaire pour les assertions
                TransactionId = command.TransactionId
            };

            var abonnement = new Abonnement
            {
                // Complète ici les "required" si ton modèle en a :
                Id = Guid.NewGuid()
            };

            var startCommand = new DemarrerAbonnementCommand
            {
                // idem, pas forcément besoin pour les assertions
                Id = abonnement.Id
            };

            var abonnementLance = new Abonnement
            {
                // idem, complète les required si besoin
                Id = Guid.NewGuid()
            };

            _mapperMock
                .Setup(m => m.Map<RenseignerAbonnementCBInfosCommand>(command))
                .Returns(majCommand);

            _mediatorMock
                .Setup(m => m.Send(majCommand, cancellationToken))
                .ReturnsAsync(abonnement);

            _mapperMock
                .Setup(m => m.Map<DemarrerAbonnementCommand>(abonnement))
                .Returns(startCommand);

            _mediatorMock
                .Setup(m => m.Send(startCommand, cancellationToken))
                .ReturnsAsync(abonnementLance);

            // Act
            Abonnement result = await _handler.Handle(command, cancellationToken);

            // Assert
            Assert.That(result, Is.SameAs(abonnementLance));

            _mapperMock.Verify(m =>
                    m.Map<RenseignerAbonnementCBInfosCommand>(command),
                Times.Once);

            _mediatorMock.Verify(m =>
                    m.Send(majCommand, cancellationToken),
                Times.Once);

            _mapperMock.Verify(m =>
                    m.Map<DemarrerAbonnementCommand>(abonnement),
                Times.Once);

            _mediatorMock.Verify(m =>
                    m.Send(startCommand, cancellationToken),
                Times.Once);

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
        public void Handle_When_First_Command_Fails_Should_Rollback_And_Throw()
        {
            // Arrange
            var cancellationToken = new CancellationTokenSource().Token;

            var command = new CreerAbonnementPaiementRecurrentCommand
            {
                TransactionId = Guid.NewGuid()
            };

            var majCommand = new RenseignerAbonnementCBInfosCommand
            {
                TransactionId = command.TransactionId
            };

            _mapperMock
                .Setup(m => m.Map<RenseignerAbonnementCBInfosCommand>(command))
                .Returns(majCommand);

            var innerException = new InvalidOperationException("boom");

            _mediatorMock
                .Setup(m => m.Send(majCommand, cancellationToken))
                .ThrowsAsync(innerException);

            // Act
            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await _handler.Handle(command, cancellationToken));

            // Assert
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Is.EqualTo("boom"));

            _transactionMock.Verify(t =>
                    t.RollbackAsync(cancellationToken),
                Times.Once);

            _transactionMock.Verify(t =>
                    t.CommitAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            _contextMock.Verify(c =>
                    c.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            // On vérifie qu'on ne va pas jusqu'au DemarrerAbonnementCommand
            _mapperMock.Verify(m =>
                    m.Map<DemarrerAbonnementCommand>(It.IsAny<Abonnement>()),
                Times.Never);

            _mediatorMock.Verify(m =>
                    m.Send(It.IsAny<DemarrerAbonnementCommand>(), It.IsAny<CancellationToken>()),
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
}
