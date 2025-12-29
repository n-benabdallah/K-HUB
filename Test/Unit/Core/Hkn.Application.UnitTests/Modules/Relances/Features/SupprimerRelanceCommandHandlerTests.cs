using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class SupprimerRelanceCommandHandlerTests
{
    private Mock<ILiensRelancesService> _liensRelancesServiceMock = null!;
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensRelancesServiceMock = new Mock<ILiensRelancesService>();
        _relancesServiceMock = new Mock<IRelancesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_liensRelancesServiceMock.Object);
        services.AddSingleton(_relancesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Enregistre tous les handlers de l’assembly Relances (dont SupprimerRelanceCommand.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SupprimerRelanceCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task SupprimerRelanceCommand_Should_Delete_Relance_And_Lien_And_SaveChanges()
    {
        // ARRANGE
        var relanceId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var suppressionToken = Guid.NewGuid();

        var command = new SupprimerRelanceCommand
        {
            Id = relanceId,
            SuppressionToken = suppressionToken
        };

        var lien = new LienRelance
        {
            Id = relanceId,
            ModuleId = moduleId
        };

        var dtoRelance = new Relance
        {
            Id = relanceId,
            ModuleId = moduleId
        };

        var relanceSupprimee = new Relance
        {
            Id = relanceId,
            ModuleId = moduleId
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtoRelance);

        _relancesServiceMock
            .Setup(x => x.DeleteRelanceAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(relanceSupprimee);

        _liensRelancesServiceMock
            .Setup(x => x.DeleteLienRelanceAsync(
                relanceId,
                suppressionToken,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(relanceId);
        result.ModuleId.Should().Be(moduleId);

        _liensRelancesServiceMock.Verify(
            x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.DeleteRelanceAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _liensRelancesServiceMock.Verify(
            x => x.DeleteLienRelanceAsync(
                relanceId,
                suppressionToken,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerRelanceCommand_Should_Propagate_Exception_When_Lien_Not_Found()
    {
        // ARRANGE
        var relanceId = Guid.NewGuid();

        var command = new SupprimerRelanceCommand
        {
            Id = relanceId
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Lien de relance introuvable"));

        // ACT
        Func<Task> act = async () => await _mediator.Send(command);

        // ASSERT
        var ex = await act.Should().ThrowAsync<ArgumentException>();
        ex.Which.Message.Should().Be("Lien de relance introuvable");

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _relancesServiceMock.Verify(
            x => x.DeleteRelanceAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _liensRelancesServiceMock.Verify(
            x => x.DeleteLienRelanceAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
