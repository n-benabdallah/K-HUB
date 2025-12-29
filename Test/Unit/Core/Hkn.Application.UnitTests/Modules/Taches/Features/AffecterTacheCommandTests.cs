using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class AffecterTacheCommandTests
{
    private Mock<ITachesService> _tachesServiceMock = null!;
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMapper _mapper = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _tachesServiceMock = new Mock<ITachesService>();
        _liensTachesServiceMock = new Mock<ILiensTachesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(AffecterTacheCommand).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_tachesServiceMock.Object);
        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(AffecterTacheCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task AffecterTache_Should_Set_PersonneAffectee_And_AffectationDate_And_Update_Tache()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var personneId = Guid.NewGuid();

        var lienTache = new LienTache
        {
            Id = tacheId,
            ModuleId = moduleId
        };

        var existingTache = new Tache
        {
            Id = moduleId,
            ModuleId = moduleId,
            Titre = "Tâche à affecter"
            // autres required si besoin
        };

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(tacheId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lienTache);

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTache);

        _tachesServiceMock
            .Setup(x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tache t, CancellationToken _) => t);

        var command = new AffecterTacheCommand
        {
            TacheId = tacheId,
            PersonneAffecteeId = personneId
        };

        // Act
        var result = await _mediator.Send(command);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(moduleId);
        result.PersonneAffecteeId.Should().Be(personneId);
        result.AffectationDate.Should().NotBeNull();

        _liensTachesServiceMock.Verify(
            x => x.GetLienTacheByIdAsync(tacheId, It.IsAny<CancellationToken>()),
            Times.Once);

        _tachesServiceMock.Verify(
            x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _tachesServiceMock.Verify(
            x => x.UpdateTacheAsync(
                It.Is<Tache>(t =>
                    t.PersonneAffecteeId == personneId &&
                    t.AffectationDate != null),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task AffecterTache_When_LienTache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var personneId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(tacheId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de tâche introuvable"));

        var command = new AffecterTacheCommand
        {
            TacheId = tacheId,
            PersonneAffecteeId = personneId
        };

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(command);

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _tachesServiceMock.Verify(
            x => x.GetTacheByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _tachesServiceMock.Verify(
            x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AffecterTache_When_Tache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var tacheId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var personneId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(tacheId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { Id = tacheId, ModuleId = moduleId });

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Tâche introuvable"));

        var command = new AffecterTacheCommand
        {
            TacheId = tacheId,
            PersonneAffecteeId = personneId
        };

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(command);

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _tachesServiceMock.Verify(
            x => x.UpdateTacheAsync(It.IsAny<Tache>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}