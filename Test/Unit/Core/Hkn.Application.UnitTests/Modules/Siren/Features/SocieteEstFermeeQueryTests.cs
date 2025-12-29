using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Siren.Features;

[TestFixture]
public class SocieteEstFermeeQueryTests
{
    private Mock<ISirenService> _sirenServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _sirenServiceMock = new Mock<ISirenService>();

        var services = new ServiceCollection();

        // LoggerFactory requis par MediatR (comme dans tes autres tests Application)
        var loggerFactory = LoggerFactory.Create(builder => { });
        services.AddSingleton(loggerFactory);

        // ISirenService mocké
        services.AddSingleton(_sirenServiceMock.Object);

        // Handlers de l’assembly contenant SocieteEstFermeeQuery
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SocieteEstFermeeQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_True_When_Service_Returns_True()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.IsFermeeAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var query = new SocieteEstFermeeQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().BeTrue();

        _sirenServiceMock.Verify(
            s => s.IsFermeeAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Return_False_When_Service_Returns_False()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.IsFermeeAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var query = new SocieteEstFermeeQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().BeFalse();

        _sirenServiceMock.Verify(
            s => s.IsFermeeAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.IsFermeeAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((bool?)null);

        var query = new SocieteEstFermeeQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
