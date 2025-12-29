using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Mandats;

[TestFixture]
public class DesactiverMandatCommandTests
{
    private IMediator _mediator = null!;
    private Mock<IMandatsService> _mandatsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    [SetUp]
    public void SetUp()
    {
        _mandatsServiceMock = new Mock<IMandatsService>();
        _contextMock = new Mock<IHokenDbContext>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<DesactiverMandatCommand>());

        // Injections des mocks
        services.AddScoped(_ => _mandatsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_DeactivateMandatAsync_SaveChanges_And_Return_Result()
    {
        // Arrange
        var mandatId = Guid.NewGuid();
        var expectedMandat = (Mandat)null!; // on n'a pas besoin de l'instancier pour ce test

        var cancellationToken = new CancellationTokenSource().Token;

        _mandatsServiceMock
            .Setup(s => s.DeactivateMandatAsync(
                mandatId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedMandat);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new DesactiverMandatCommand
        {
            MandatId = mandatId
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedMandat));

        _mandatsServiceMock.Verify(s =>
                s.DeactivateMandatAsync(
                    mandatId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
