using FluentAssertions;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class FiltrerLiensRelancesQueryHandlerTests
{
    private Mock<ILiensRelancesService> _liensRelancesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensRelancesServiceMock = new Mock<ILiensRelancesService>();

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_liensRelancesServiceMock.Object);

        // Enregistre tous les handlers de l’assembly Relances (dont FiltrerLiensRelancesQuery.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(FiltrerLiensRelancesQuery).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerLiensRelancesQuery_Should_Call_Service_With_Filtre_And_Return_List()
    {
        // ARRANGE
        var filtre = new LienRelanceFiltre
        {
            // Tu peux renseigner ici des critères si tu en as (CoucheMetier, Module, etc.)
        };

        var query = new FiltrerLiensRelancesQuery
        {
            Filtre = filtre
        };

        var liens = new List<LienRelance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid()
            },
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid()
            }
        };

        _liensRelancesServiceMock
            .Setup(x => x.FilterLiensRelancesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(liens);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(liens);

        _liensRelancesServiceMock.Verify(
            x => x.FilterLiensRelancesAsync(
                It.Is<LienRelanceFiltre>(f => f == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerLiensRelancesQuery_Should_Propagate_Exception_From_Service()
    {
        // ARRANGE
        var filtre = new LienRelanceFiltre();
        var query = new FiltrerLiensRelancesQuery { Filtre = filtre };

        _liensRelancesServiceMock
            .Setup(x => x.FilterLiensRelancesAsync(filtre, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("erreur filtre liens"));

        // ACT
        Func<Task> act = async () => await _mediator.Send(query);

        // ASSERT
        var ex = await act.Should().ThrowAsync<InvalidOperationException>();
        ex.Which.Message.Should().Be("erreur filtre liens");
    }
}
