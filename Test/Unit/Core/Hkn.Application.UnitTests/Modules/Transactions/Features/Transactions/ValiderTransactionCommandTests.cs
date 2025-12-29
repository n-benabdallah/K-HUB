using System;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ValiderTransactionCommandTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _contextMock = new Mock<IHokenDbContext>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<ValiderTransactionCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    private static TransactionCB CreateBaseTransaction(TransactionStatut statut)
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction de test",
            // ce qui nous intéresse ici
            Statut = statut
        };
    }

    [Test]
    public void Handle_Should_Throw_When_Transaction_Already_Effectue()
    {
        // Arrange
        var transaction = CreateBaseTransaction(TransactionStatut.Effectue);
        var command = new ValiderTransactionCommand { Id = transaction.Id };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act & Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(async () =>
            await _mediator.Send(command, cancellationToken));

        Assert.That(ex!.Message, Is.EqualTo("La transaction a déjà été validée"));

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Handle_Should_Set_Statut_To_Effectue_Update_And_SaveChanges()
    {
        // Arrange
        var transaction = CreateBaseTransaction(TransactionStatut.Attente);
        var command = new ValiderTransactionCommand { Id = transaction.Id };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // On renvoie la même instance en "transaction mise à jour"
        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.Is<Transaction>(t =>
                    ReferenceEquals(t, transaction) &&
                    t.Statut == TransactionStatut.Effectue),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(transaction));

        // Le statut de la DTO récupérée doit avoir été modifié avant l'update
        Assert.That(transaction.Statut, Is.EqualTo(TransactionStatut.Effectue));

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionByIdAsync(
                    transaction.Id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(
                    It.Is<Transaction>(t =>
                        ReferenceEquals(t, transaction) &&
                        t.Statut == TransactionStatut.Effectue),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
