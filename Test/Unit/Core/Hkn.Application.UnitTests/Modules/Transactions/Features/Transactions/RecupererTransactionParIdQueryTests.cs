using System;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class RecupererTransactionParIdQueryTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<RecupererTransactionParIdQuery>());

        // Injection du mock
        services.AddScoped(_ => _transactionsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GetTransactionByIdAsync_And_Return_Result()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedTransaction = (Transaction)null!; // pas besoin de l'instancier pour ce test

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTransaction);

        var query = new RecupererTransactionParIdQuery
        {
            Id = id
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedTransaction));

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionByIdAsync(
                    id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
