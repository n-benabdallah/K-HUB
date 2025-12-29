using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Mandats;

[TestFixture]
public class RecupererMandatParIdQueryTests
{
    private IMediator _mediator = null!;
    private Mock<IMandatsService> _mandatsServiceMock = null!;

    [SetUp]
    public void SetUp()
    {
        _mandatsServiceMock = new Mock<IMandatsService>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<RecupererMandatParIdQuery>());

        // Injection du mock
        services.AddScoped(_ => _mandatsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GetMandatByIdAsync_And_Return_Result()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedMandat = (Mandat)null!; // pas besoin d'instancier pour ce test

        var cancellationToken = new CancellationTokenSource().Token;

        _mandatsServiceMock
            .Setup(s => s.GetMandatByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedMandat);

        var query = new RecupererMandatParIdQuery
        {
            Id = id
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedMandat));

        _mandatsServiceMock.Verify(s =>
                s.GetMandatByIdAsync(
                    id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
