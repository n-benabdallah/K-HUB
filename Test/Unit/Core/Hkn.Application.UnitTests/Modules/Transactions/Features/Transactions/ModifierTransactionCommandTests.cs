using System;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionCommandTests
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
            cfg.RegisterServicesFromAssemblyContaining<ModifierTransactionCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_UpdateTransaction_SaveChanges_And_Return_Transaction()
    {
        // Arrange
        // On utilise une TransactionCB concrète qui hérite de Transaction,
        // en initialisant les propriétés required.
        var inputTransactionCb = new TransactionCB
        {
            Id = Guid.NewGuid(),
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction de test"
        };

        Transaction inputTransaction = inputTransactionCb;
        Transaction updatedTransaction = inputTransactionCb;

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.Is<Transaction>(t => t == inputTransaction),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedTransaction);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new ModifierTransactionCommand
        {
            Transaction = inputTransaction
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedTransaction));

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(
                    It.Is<Transaction>(t => t == inputTransaction),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
