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
public class CreerTransactionRibCommandTests
{
    private IMediator _mediator = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;

    [SetUp]
    public void SetUp()
    {
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR sur l’assembly de la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreerTransactionRibCommand>());

        // Injections des mocks
        services.AddScoped(_ => _contextMock.Object);
        services.AddScoped(_ => _mapperMock.Object);
        services.AddScoped(_ => _transactionsRibServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Map_Command_Call_Service_SaveChanges_And_Return_Result()
    {
        // Arrange
        var command = new CreerTransactionRibCommand
        {
            // pas besoin d'une vraie valeur métier ici, juste quelque chose
            Type = default,
            Titulaire = "John Doe",
            Domiciliation = "BANQUE DE TEST",
            Iban = "FR7612345678901234567890123",
            Bic = "TESTFRPPXXX"
        };

        // On évite les problèmes de required en n'instanciant pas réellement TransactionRib
        var dtoTransactionRib = (TransactionRib)null!;
        var createdTransactionRib = (TransactionRib)null!;

        var cancellationToken = new CancellationTokenSource().Token;

        _mapperMock
            .Setup(m => m.Map<TransactionRib>(It.IsAny<CreerTransactionRibCommand>()))
            .Returns(dtoTransactionRib);

        _transactionsRibServiceMock
            .Setup(s => s.CreateTransactionRibAsync(
                dtoTransactionRib,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTransactionRib);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(createdTransactionRib));

        _mapperMock.Verify(m =>
                m.Map<TransactionRib>(It.Is<CreerTransactionRibCommand>(c => c == command)),
            Times.Once);

        _transactionsRibServiceMock.Verify(s =>
                s.CreateTransactionRibAsync(
                    dtoTransactionRib,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
