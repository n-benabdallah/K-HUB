using System.Collections.Generic;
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
public class FiltrerTransactionsVirementQueryTests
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
            cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsVirementQuery>());

        // Injection du mock de service
        services.AddScoped(_ => _transactionsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_FilterTransactionsAsync_And_Return_Result()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            // Propriétés éventuelles si besoin dans d'autres tests.
        };

        // On se contente d'une liste vide pour ne pas avoir à instancier TransactionVirement.
        var expectedList = new List<TransactionVirement>();

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.FilterTransactionsAsync<TransactionVirement, TransactionVirementFiltre>(
                It.Is<TransactionVirementFiltre>(f => ReferenceEquals(f, filtre)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedList);

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _transactionsServiceMock.Verify(s =>
                s.FilterTransactionsAsync<TransactionVirement, TransactionVirementFiltre>(
                    It.Is<TransactionVirementFiltre>(f => ReferenceEquals(f, filtre)),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
