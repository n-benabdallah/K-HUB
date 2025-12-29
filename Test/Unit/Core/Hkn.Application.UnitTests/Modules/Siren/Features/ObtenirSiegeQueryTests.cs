using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Siren.Features;

[TestFixture]
public class ObtenirSiegeQueryTests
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

        // Enregistre les handlers de l’assembly contenant ObtenirSiegeQuery
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirSiegeQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_Siege_When_Service_Returns_Value()
    {
        // ARRANGE
        var siren = "123456789";

        var siege = new Siege
        {
            Siret = "12345678900019",
            NomCommercial = "Siège social",
            EstSiege = true
        };

        _sirenServiceMock
            .Setup(s => s.GetSiegeAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siege);

        var query = new ObtenirSiegeQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().BeSameAs(siege);
        result.EstSiege.Should().BeTrue();
        result.Siret.Should().Be("12345678900019");
        result.NomCommercial.Should().Be("Siège social");

        _sirenServiceMock.Verify(
            s => s.GetSiegeAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetSiegeAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Siege?)null);

        var query = new ObtenirSiegeQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
