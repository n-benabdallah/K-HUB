using System.Collections.Generic;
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
public class FiltrerTransactionsRibQueryTests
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
            cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsRibQuery>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsRibServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_FilterTransactionsRibsAsync_And_Return_Result()
    {
        // Arrange
        // On ne s'embête pas avec les required de TransactionRibFiltre :
        // on teste juste l'orchestration.
        var filtre = (TransactionRibFiltre)null!;
        var expectedList = new List<TransactionRib>();

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsRibServiceMock
            .Setup(s => s.FilterTransactionsRibsAsync(
                It.Is<TransactionRibFiltre>(f => f == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedList);

        var query = new FiltrerTransactionsRibQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _transactionsRibServiceMock.Verify(s =>
                s.FilterTransactionsRibsAsync(
                    It.Is<TransactionRibFiltre>(f => f == filtre),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
