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
public class ObtenirCoordonneesPostalesQueryTests
{
    private Mock<ISirenService> _sirenServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _sirenServiceMock = new Mock<ISirenService>();

        var services = new ServiceCollection();

        // LoggerFactory requis par MediatR (comme dans tes autres tests)
        var loggerFactory = LoggerFactory.Create(builder => { });
        services.AddSingleton(loggerFactory);

        // ISirenService mocké
        services.AddSingleton(_sirenServiceMock.Object);

        // Enregistre tous les handlers de l’assembly Application (Siren)
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirCoordonneesPostalesQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_Coordonnees_When_Service_Returns_Value()
    {
        // ARRANGE
        var siren = "123456789";

        var coordonnees = new CoordonneesPostales
        {
            CodePostal = "75002",
            LibelleCommune = "PARIS",
            Adresse = "10 RUE DE LA PAIX"
        };

        _sirenServiceMock
            .Setup(s => s.GetCoordonneesPostalesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(coordonnees);

        var query = new ObtenirCoordonneesPostalesQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().BeSameAs(coordonnees);
        result.CodePostal.Should().Be("75002");
        result.LibelleCommune.Should().Be("PARIS");
        result.Adresse.Should().Be("10 RUE DE LA PAIX");

        _sirenServiceMock.Verify(
            s => s.GetCoordonneesPostalesAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetCoordonneesPostalesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CoordonneesPostales?)null);

        var query = new ObtenirCoordonneesPostalesQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
