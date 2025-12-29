using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class RecupererTacheByIdQueryTests
{
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private Mock<ITachesService> _tachesServiceMock = null!;
    private Mock<ILiensNotesService> _liensNotesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensTachesServiceMock = new Mock<ILiensTachesService>();
        _tachesServiceMock = new Mock<ITachesService>();
        _liensNotesServiceMock = new Mock<ILiensNotesService>();

        var services = new ServiceCollection();

        // 🔑 LoggerFactory requis par MediatR (LicenseAccessor)
        var loggerFactory = LoggerFactory.Create(builder => { /* pas besoin de sortie en test */ });
        services.AddSingleton<ILoggerFactory>(loggerFactory);

        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_tachesServiceMock.Object);
        services.AddSingleton(_liensNotesServiceMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(RecupererTacheByIdQuery).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task RecupererTacheById_Should_Return_LienTache_With_Tache_And_LiensNotes()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var tacheId = Guid.NewGuid();

        var lienTache = new LienTache
        {
            Id = id,
            ModuleId = moduleId
        };

        var tache = new Tache
        {
            Id = tacheId,
            ModuleId = moduleId,
            Titre = "titre"
        };

        var liensNotes = new List<LienNote>
        {
            new() { Id = Guid.NewGuid(), ModuleId = moduleId }
        };

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lienTache);

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tache);

        _liensNotesServiceMock
            .Setup(x => x.GetLiensNotesByCoucheMetierAsync(
                tache.Id,
                LienNoteCoucheMetier.Tache,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(liensNotes);

        // Act
        var result = await _mediator.Send(new RecupererTacheByIdQuery { Id = id });

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(id);

        result.Tache.Should().NotBeNull();
        result.Tache!.Id.Should().Be(tacheId);

        result.LiensNotes.Should().NotBeNull();
        result.LiensNotes!.Should().HaveCount(1);
    }

    [Test]
    public async Task RecupererTacheById_When_LienTache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de tâche introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new RecupererTacheByIdQuery { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _tachesServiceMock.Verify(
            x => x.GetTacheByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _liensNotesServiceMock.Verify(
            x => x.GetLiensNotesByCoucheMetierAsync(
                It.IsAny<Guid>(),
                It.IsAny<LienNoteCoucheMetier>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RecupererTacheById_When_Tache_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var lienTache = new LienTache
        {
            Id = id,
            ModuleId = moduleId
        };

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lienTache);

        _tachesServiceMock
            .Setup(x => x.GetTacheByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Tâche introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new RecupererTacheByIdQuery { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _liensNotesServiceMock.Verify(
            x => x.GetLiensNotesByCoucheMetierAsync(
                It.IsAny<Guid>(),
                It.IsAny<LienNoteCoucheMetier>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
