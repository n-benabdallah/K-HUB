using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsPrelevementCBQueryTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();

        var services = new ServiceCollection();

        // 🔹 Nécessaire pour MediatR.Licensing : enregistre ILoggerFactory
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsPrelevementCBQuery>());

        // Injection du mock
        services.AddScoped(_ => _transactionsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_FilterTransactionsAsync_And_Return_Result()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre
        {
            // Propriétés de filtre éventuelles si besoin
        };

        var expectedList = new List<TransactionPrelevementCB>
        {
            new TransactionPrelevementCB
            {
                Id = Guid.NewGuid(),
                // propriétés required héritées de Transaction
                CreationDate = DateTime.UtcNow,
                ModificationDate = DateTime.UtcNow,
                EstSupprime = false,
                Libelle = "Test transaction prélèvement CB"
            }
        };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.FilterTransactionsAsync<TransactionPrelevementCB, TransactionPrelevementCBFiltre>(
                It.Is<TransactionPrelevementCBFiltre>(f => ReferenceEquals(f, filtre)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedList);

        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _transactionsServiceMock.Verify(s =>
                s.FilterTransactionsAsync<TransactionPrelevementCB, TransactionPrelevementCBFiltre>(
                    It.Is<TransactionPrelevementCBFiltre>(f => ReferenceEquals(f, filtre)),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
