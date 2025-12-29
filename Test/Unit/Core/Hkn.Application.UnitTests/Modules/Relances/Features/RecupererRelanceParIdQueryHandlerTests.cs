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
public class RecupererRelanceParIdQueryHandlerTests
{
    private Mock<ILiensRelancesService> _liensRelancesServiceMock = null!;
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensRelancesServiceMock = new Mock<ILiensRelancesService>();
        _relancesServiceMock = new Mock<IRelancesService>();

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_liensRelancesServiceMock.Object);
        services.AddSingleton(_relancesServiceMock.Object);

        // Enregistre tous les handlers de l’assembly Relances (dont RecupererRelanceParIdQuery.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RecupererRelanceParIdQuery).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task RecupererRelanceParIdQuery_Should_Return_LienRelance_With_Relance_Populated()
    {
        // ARRANGE
        var lienId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var query = new RecupererRelanceParIdQuery
        {
            Id = lienId
        };

        var lien = new LienRelance
        {
            Id = lienId,
            ModuleId = moduleId
        };

        var relance = new Relance
        {
            Id = lienId,
            ModuleId = moduleId
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(lienId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(relance);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(lienId);
        result.ModuleId.Should().Be(moduleId);
        result.Relance.Should().NotBeNull();
        result.Relance.Should().Be(relance);

        _liensRelancesServiceMock.Verify(
            x => x.GetLienRelanceByIdAsync(lienId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererRelanceParIdQuery_Should_Propagate_Exception_When_Lien_Not_Found()
    {
        // ARRANGE
        var lienId = Guid.NewGuid();

        var query = new RecupererRelanceParIdQuery
        {
            Id = lienId
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(lienId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Lien introuvable"));

        // ACT
        Func<Task> act = async () => await _mediator.Send(query);

        // ASSERT
        var ex = await act.Should().ThrowAsync<ArgumentException>();
        ex.Which.Message.Should().Be("Lien introuvable");

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
