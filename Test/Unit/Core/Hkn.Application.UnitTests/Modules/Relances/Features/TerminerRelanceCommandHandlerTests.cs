using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class TerminerRelanceCommandHandlerTests
{
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private Mock<ILiensRelancesService> _liensRelancesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _relancesServiceMock = new Mock<IRelancesService>();
        _liensRelancesServiceMock = new Mock<ILiensRelancesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_relancesServiceMock.Object);
        services.AddSingleton(_liensRelancesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Enregistre tous les handlers (dont TerminerRelanceCommand.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TerminerRelanceCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task TerminerRelanceCommand_Should_Set_Statut_Termine_And_Update_Relance()
    {
        // ARRANGE
        var relanceId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var command = new TerminerRelanceCommand
        {
            Id = relanceId
        };

        var lien = new LienRelance
        {
            Id = relanceId,
            ModuleId = moduleId
        };

        var dto = new Relance
        {
            Id = relanceId,
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours,
            DebutDate = DateTimeOffset.UtcNow.AddHours(-1),
            FinDate = DateTimeOffset.UtcNow.AddDays(1)
        };

        var relanceTerminee = new Relance
        {
            Id = relanceId,
            ModuleId = moduleId,
            Statut = RelanceStatut.Termine,
            DebutDate = dto.DebutDate,
            FinDate = dto.FinDate
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        _relancesServiceMock
            .Setup(x => x.UpdateRelanceAsync(
                It.Is<Relance>(r => r.Id == relanceId && r.Statut == RelanceStatut.Termine),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(relanceTerminee);

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(relanceId);
        result.ModuleId.Should().Be(moduleId);
        result.Statut.Should().Be(RelanceStatut.Termine);

        _liensRelancesServiceMock.Verify(
            x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.UpdateRelanceAsync(
                It.Is<Relance>(r => r.Id == relanceId && r.Statut == RelanceStatut.Termine),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestCase(RelanceStatut.Cree)]
    [TestCase(RelanceStatut.Prevu)]
    public async Task TerminerRelanceCommand_Should_Throw_When_Relance_Not_Started(RelanceStatut statutInitial)
    {
        // ARRANGE
        var relanceId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var command = new TerminerRelanceCommand
        {
            Id = relanceId
        };

        var lien = new LienRelance
        {
            Id = relanceId,
            ModuleId = moduleId
        };

        var dto = new Relance
        {
            Id = relanceId,
            ModuleId = moduleId,
            Statut = statutInitial,
            DebutDate = DateTimeOffset.UtcNow.AddHours(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(1)
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByIdAsync(relanceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // ACT
        Func<Task> act = async () => await _mediator.Send(command);

        // ASSERT
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("On ne peut pas terminer une relance qui n'a pas commencé. Il faut l'annuler.");

        _relancesServiceMock.Verify(
            x => x.UpdateRelanceAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task TerminerRelanceCommand_Should_Propagate_Exception_When_Lien_Not_Found()
    {
        // ARRANGE
        var relanceId = Guid.NewGuid();

        var command = new TerminerRelanceCommand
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
            x => x.UpdateRelanceAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
