using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Mandats;

[TestFixture]
public class FiltrerMandatsQueryTests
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
            cfg.RegisterServicesFromAssemblyContaining<FiltrerMandatsQuery>());

        // Injection du mock
        services.AddScoped(_ => _mandatsServiceMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_FilterMandatsAsync_And_Return_Result()
    {
        // Arrange
        var filtre = (MandatFiltre)null!;
        var expectedList = new List<Mandat>();

        var cancellationToken = new CancellationTokenSource().Token;

        _mandatsServiceMock
            .Setup(s => s.FilterMandatsAsync(
                It.Is<MandatFiltre>(f => f == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedList);

        var query = new FiltrerMandatsQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _mandatsServiceMock.Verify(s =>
                s.FilterMandatsAsync(
                    It.Is<MandatFiltre>(f => f == filtre),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
