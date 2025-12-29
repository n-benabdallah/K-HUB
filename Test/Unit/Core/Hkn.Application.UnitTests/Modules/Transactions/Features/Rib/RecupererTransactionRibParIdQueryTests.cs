using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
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
public class RecupererTransactionRibParIdQueryTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<RecupererTransactionRibParIdQuery>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsRibServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);
        services.AddScoped(_ => _mapperMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GetTransactionRibByIdAsync_And_Return_Result()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedTransactionRib = (TransactionRib)null!; // pas besoin de l'instancier pour ce test

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTransactionRib);

        var query = new RecupererTransactionRibParIdQuery
        {
            Id = id
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedTransactionRib));

        _transactionsRibServiceMock.Verify(s =>
                s.GetTransactionRibByIdAsync(
                    id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
