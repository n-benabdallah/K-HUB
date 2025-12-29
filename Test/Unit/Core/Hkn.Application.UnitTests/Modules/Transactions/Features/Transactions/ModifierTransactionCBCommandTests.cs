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
public class ModifierTransactionCBCommandTests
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
            cfg.RegisterServicesFromAssemblyContaining<ModifierTransactionCBCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_UpdateTransactionCB_SaveChanges_And_Return_Transaction()
    {
        // Arrange
        var inputTransaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            // Propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction CB de test"
        };

        // On peut faire comme si le service renvoyait la même instance
        var updatedTransaction = inputTransaction;

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionCBAsync(
                It.Is<TransactionCB>(t => t == inputTransaction),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedTransaction);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new ModifierTransactionCBCommand
        {
            Transaction = inputTransaction
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedTransaction));

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionCBAsync(
                    It.Is<TransactionCB>(t => t == inputTransaction),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
