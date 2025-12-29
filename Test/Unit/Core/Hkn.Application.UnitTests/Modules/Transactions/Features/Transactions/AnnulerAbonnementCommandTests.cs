using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Abonnements.Features.Abonnements;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework.Internal;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class AnnulerAbonnementCommandTests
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
        services.AddLogging(); // fournit un ILoggerFactory pour MediatR.Licensing

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<AnnulerAbonnementCommand>());

        // Injections des mocks
        services.AddScoped(_ => _abonnementsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Cancel_Abonnement_SaveChanges_And_Return_Result()
    {
        // Arrange
        var abonnementId = Guid.NewGuid();
        var cancellationToken = new CancellationTokenSource().Token;

        var expectedAbonnement = new Abonnement
        {
            Id = abonnementId
            // autres propriétés éventuelles si tu veux
        };

        _abonnementsServiceMock
            .Setup(s => s.CancelAbonnementAsync(
                abonnementId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedAbonnement);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new AnnulerAbonnementCommand
        {
            Id = abonnementId
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedAbonnement));

        _abonnementsServiceMock.Verify(s =>
                s.CancelAbonnementAsync(
                    abonnementId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
