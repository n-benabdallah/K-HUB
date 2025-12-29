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
public class LancerRelanceCommandHandlerTests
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

        // Enregistre tous les handlers (dont LancerRelanceCommand.Handler)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LancerRelanceCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task LancerRelanceCommand_Should_Execute_And_Follow_Success_Flow()
    {
        // ARRANGE
        var externalModuleId = Guid.NewGuid();   // ModuleId passé dans la commande
        var lienId = Guid.NewGuid();
        var relanceModuleId = Guid.NewGuid();

        var command = new LancerRelanceCommand
        {
            ModuleId = externalModuleId
        };

        var lien = new LienRelance
        {
            Id = lienId,
            ModuleId = relanceModuleId
        };

        var dtoInitiale = new Relance
        {
            Id = lienId,
            ModuleId = relanceModuleId,
            Statut = RelanceStatut.Cree,
            DebutDate = DateTimeOffset.UtcNow.AddDays(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10)
        };

        var dtoApresExecution = new Relance
        {
            Id = lienId,
            ModuleId = relanceModuleId,
            Statut = RelanceStatut.EnCours,
            DebutDate = dtoInitiale.DebutDate,
            FinDate = dtoInitiale.FinDate
        };

        var dtoApresSucces = new Relance
        {
            Id = lienId,
            ModuleId = relanceModuleId,
            Statut = RelanceStatut.Termine,
            DebutDate = dtoInitiale.DebutDate,
            FinDate = dtoInitiale.FinDate
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByExterneIdAsync(externalModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(relanceModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtoInitiale);

        _relancesServiceMock
            .Setup(x => x.ExecuteRelanceAsync(dtoInitiale, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtoApresExecution);

        _relancesServiceMock
            .Setup(x => x.FollowingSuccessfulExecutionAsync(dtoApresExecution, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtoApresSucces);

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(lienId);
        result.ModuleId.Should().Be(relanceModuleId);
        result.Statut.Should().Be(RelanceStatut.Termine);

        _liensRelancesServiceMock.Verify(
            x => x.GetLienRelanceByExterneIdAsync(externalModuleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.GetRelanceByIdAsync(relanceModuleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.ExecuteRelanceAsync(dtoInitiale, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.FollowingSuccessfulExecutionAsync(dtoApresExecution, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.FollowingFailureExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task LancerRelanceCommand_Should_Throw_When_Relance_Does_Not_Exist()
    {
        // ARRANGE
        var externalModuleId = Guid.NewGuid();
        var lienId = Guid.NewGuid();
        var relanceModuleId = Guid.NewGuid();

        var command = new LancerRelanceCommand
        {
            ModuleId = externalModuleId
        };

        var lien = new LienRelance
        {
            Id = lienId,
            ModuleId = relanceModuleId
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByExterneIdAsync(externalModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(relanceModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Relance?)null);

        // ACT
        Func<Task> act = async () => await _mediator.Send(command);

        // ASSERT
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Cette relance n'existe pas");

        _relancesServiceMock.Verify(
            x => x.ExecuteRelanceAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _relancesServiceMock.Verify(
            x => x.FollowingSuccessfulExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _relancesServiceMock.Verify(
            x => x.FollowingFailureExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase(RelanceStatut.Annule)]
    [TestCase(RelanceStatut.Termine)]
    public async Task LancerRelanceCommand_Should_Throw_When_Relance_Is_Annule_Or_Termine(RelanceStatut statut)
    {
        // ARRANGE
        var externalModuleId = Guid.NewGuid();
        var lienId = Guid.NewGuid();
        var relanceModuleId = Guid.NewGuid();

        var command = new LancerRelanceCommand
        {
            ModuleId = externalModuleId
        };

        var lien = new LienRelance
        {
            Id = lienId,
            ModuleId = relanceModuleId
        };

        var dto = new Relance
        {
            Id = lienId,
            ModuleId = relanceModuleId,
            Statut = statut,
            DebutDate = DateTimeOffset.UtcNow.AddDays(-1),
            FinDate = DateTimeOffset.UtcNow.AddDays(1)
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByExterneIdAsync(externalModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(relanceModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // ACT
        Func<Task> act = async () => await _mediator.Send(command);

        // ASSERT
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Cette relance ne peut pas être exécutée");

        _relancesServiceMock.Verify(
            x => x.ExecuteRelanceAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _relancesServiceMock.Verify(
            x => x.FollowingSuccessfulExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _relancesServiceMock.Verify(
            x => x.FollowingFailureExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task LancerRelanceCommand_Should_Call_Failure_Flow_When_ExecuteRelanceAsync_Throws()
    {
        // ARRANGE
        var externalModuleId = Guid.NewGuid();
        var lienId = Guid.NewGuid();
        var relanceModuleId = Guid.NewGuid();

        var command = new LancerRelanceCommand
        {
            ModuleId = externalModuleId
        };

        var lien = new LienRelance
        {
            Id = lienId,
            ModuleId = relanceModuleId
        };

        var dtoInitiale = new Relance
        {
            Id = lienId,
            ModuleId = relanceModuleId,
            Statut = RelanceStatut.Cree,
            DebutDate = DateTimeOffset.UtcNow.AddDays(1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10)
        };

        _liensRelancesServiceMock
            .Setup(x => x.GetLienRelanceByExterneIdAsync(externalModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        _relancesServiceMock
            .Setup(x => x.GetRelanceByIdAsync(relanceModuleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dtoInitiale);

        _relancesServiceMock
            .Setup(x => x.ExecuteRelanceAsync(dtoInitiale, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        _relancesServiceMock
            .Setup(x => x.FollowingFailureExecutionAsync(dtoInitiale, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Relance
            {
                Id = lienId,
                ModuleId = relanceModuleId,
                Statut = RelanceStatut.Echoue,
                DebutDate = dtoInitiale.DebutDate,
                FinDate = dtoInitiale.FinDate
            });

        // ACT
        Func<Task> act = async () => await _mediator.Send(command);

        // ASSERT
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("boom");

        _relancesServiceMock.Verify(
            x => x.ExecuteRelanceAsync(dtoInitiale, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.FollowingFailureExecutionAsync(dtoInitiale, It.IsAny<CancellationToken>()),
            Times.Once);

        _relancesServiceMock.Verify(
            x => x.FollowingSuccessfulExecutionAsync(It.IsAny<Relance>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
