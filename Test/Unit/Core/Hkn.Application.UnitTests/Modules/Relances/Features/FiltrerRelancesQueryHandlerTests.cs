using FluentAssertions;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class FiltrerRelancesQueryHandlerTests
{
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _relancesServiceMock = new Mock<IRelancesService>();

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_relancesServiceMock.Object);

        // Enregistre tous les handlers de l’assembly Relances (dont FiltrerRelancesQuery.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(FiltrerRelancesQuery).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerRelancesQuery_Should_Call_Service_With_Filtre_And_Return_List()
    {
        // ARRANGE
        var filtre = new RelanceFiltre
        {
            // remplis ce qui t’intéresse si besoin
            Statut = null,
            Type = null
        };

        var query = new FiltrerRelancesQuery
        {
            Filtre = filtre
        };

        var relances = new List<Relance>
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

        _relancesServiceMock
            .Setup(x => x.FilterRelancesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(relances);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(relances);

        _relancesServiceMock.Verify(
            x => x.FilterRelancesAsync(
                It.Is<RelanceFiltre>(f => f == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerRelancesQuery_Should_Propagate_Exception_From_Service()
    {
        // ARRANGE
        var filtre = new RelanceFiltre();
        var query = new FiltrerRelancesQuery { Filtre = filtre };

        _relancesServiceMock
            .Setup(x => x.FilterRelancesAsync(filtre, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("erreur de filtre"));

        // ACT
        Func<Task> act = async () => await _mediator.Send(query);

        // ASSERT
        var ex = await act.Should().ThrowAsync<InvalidOperationException>();
        ex.Which.Message.Should().Be("erreur de filtre");
    }
}