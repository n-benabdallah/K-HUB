using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsPrelevementSepaQueryTests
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
            cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsPrelevementSepaQuery>());

        // Injection du mock
        services.AddScoped(_ => _transactionsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_FilterTransactionsAsync_And_Return_Result()
    {
        // Arrange
        var filtre = new TransactionPrelevementSepaFiltre
        {
            // Renseigner des propriétés si besoin dans d'autres tests,
            // ici ce n'est pas nécessaire pour vérifier l'appel.
        };

        // On ne crée pas d'instance de TransactionPrelevementSepa pour éviter les required,
        // on a juste besoin d'une liste identifiée.
        var expectedList = new List<TransactionPrelevementSepa>();

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(
                It.Is<TransactionPrelevementSepaFiltre>(f => ReferenceEquals(f, filtre)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedList);

        var query = new FiltrerTransactionsPrelevementSepaQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _transactionsServiceMock.Verify(s =>
                s.FilterTransactionsAsync<TransactionPrelevementSepa, TransactionPrelevementSepaFiltre>(
                    It.Is<TransactionPrelevementSepaFiltre>(f => ReferenceEquals(f, filtre)),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
