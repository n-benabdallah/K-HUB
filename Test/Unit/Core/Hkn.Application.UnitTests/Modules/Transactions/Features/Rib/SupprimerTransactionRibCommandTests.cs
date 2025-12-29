using System;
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
public class SupprimerTransactionRibCommandTests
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
            cfg.RegisterServicesFromAssemblyContaining<SupprimerTransactionRibCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsRibServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_SoftDeleteTransactionRibAsync_SaveChanges_And_Return_Result()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedRib = (TransactionRib)null!; // pas besoin de l'instancier pour ce test

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsRibServiceMock
            .Setup(s => s.SoftDeleteTransactionRibAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedRib);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new SupprimerTransactionRibCommand
        {
            Id = id
            // SuppressionToken est généré par défaut, on n'en a pas besoin pour ce test
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedRib));

        _transactionsRibServiceMock.Verify(s =>
                s.SoftDeleteTransactionRibAsync(
                    id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
