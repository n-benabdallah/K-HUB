using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Rib;

[TestFixture]
public class ModifierTransactionRibCommandTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();
        _contextMock = new Mock<IHokenDbContext>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<ModifierTransactionRibCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsRibServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_UpdateTransactionRib_SaveChanges_And_Return_Result()
    {
        // Arrange
        // On ne crée pas l'objet pour éviter les problèmes de required,
        // on se concentre sur l'orchestration.
        var inputTransactionRib = (TransactionRib)null!;
        var updatedTransactionRib = (TransactionRib)null!;

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsRibServiceMock
            .Setup(s => s.UpdateTransactionRibAsync(
                It.Is<TransactionRib>(t => t == inputTransactionRib),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedTransactionRib);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new ModifierTransactionRibCommand
        {
            TransactionRib = inputTransactionRib
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedTransactionRib));

        _transactionsRibServiceMock.Verify(s =>
                s.UpdateTransactionRibAsync(
                    It.Is<TransactionRib>(t => t == inputTransactionRib),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
