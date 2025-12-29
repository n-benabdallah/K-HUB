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
public class ModifierAbonnementCommandTests
{
    private IMediator _mediator = null!;
    private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    [SetUp]
    public void SetUp()
    {
        _abonnementsServiceMock = new Mock<IAbonnementsService>();
        _contextMock = new Mock<IHokenDbContext>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<ModifierAbonnementCommand>());

        // Injections des mocks
        services.AddScoped(_ => _abonnementsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_UpdateSubscription_SaveChanges_And_Return_Abonnement()
    {
        // Arrange
        var inputAbonnement = (Abonnement)null!;
        var updatedAbonnement = (Abonnement)null!;

        var cancellationToken = new CancellationTokenSource().Token;

        _abonnementsServiceMock
            .Setup(s => s.UpdateSubscriptionAsync(
                It.Is<Abonnement>(a => a == inputAbonnement),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedAbonnement);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new ModifierAbonnementCommand
        {
            Abonnement = inputAbonnement
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedAbonnement));

        _abonnementsServiceMock.Verify(s =>
                s.UpdateSubscriptionAsync(
                    It.Is<Abonnement>(a => a == inputAbonnement),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
