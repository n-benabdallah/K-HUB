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
public class ObtenirEffectifQueryTests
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

        // Enregistre les handlers de l’assembly contenant ObtenirEffectifQuery
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirEffectifQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_Effectif_When_Service_Returns_Value()
    {
        // ARRANGE
        var siren = "123456789";

        var effectif = new EffectifSalarie
        {
            Effectif = "10-19",
            Annee = 2022,
            TrancheEffectif = "E"
        };

        _sirenServiceMock
            .Setup(s => s.GetEffectifAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(effectif);

        var query = new ObtenirEffectifQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().BeSameAs(effectif);
        result.Effectif.Should().Be("10-19");
        result.Annee.Should().Be(2022);
        result.TrancheEffectif.Should().Be("E");

        _sirenServiceMock.Verify(
            s => s.GetEffectifAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetEffectifAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EffectifSalarie?)null);

        var query = new ObtenirEffectifQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
