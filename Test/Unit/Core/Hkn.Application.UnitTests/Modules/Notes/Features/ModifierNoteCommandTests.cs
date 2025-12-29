using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class ModifierNoteCommandTests
{
    private Mock<INotesService> _notesServiceMock = null!;
    private Mock<ILiensNotesService> _liensNotesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMapper _mapper = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _notesServiceMock = new Mock<INotesService>();
        _liensNotesServiceMock = new Mock<ILiensNotesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(ModifierNoteCommand).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_notesServiceMock.Object);
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ModifierNoteCommand).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task ModifierNote_Should_Update_Note()
    {
        // Arrange
        var noteId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var note = new Note
        {
            Id = noteId,
            ModuleId = moduleId,
            Commentaire = "Updated comment",
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        var command = new ModifierNoteCommand { Note = note };

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(note.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = noteId, ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);

        // Act
        var result = await _mediator.Send(command);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(noteId);

        _liensNotesServiceMock.Verify(
            x => x.GetLienNoteByIdAsync(noteId, It.IsAny<CancellationToken>()),
            Times.Once);

        _notesServiceMock.Verify(
            x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierNote_When_Note_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var noteId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var note = new Note
        {
            Id = noteId,
            ModuleId = moduleId,
            Commentaire = "Updated comment",
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        var command = new ModifierNoteCommand { Note = note };

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(note.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = noteId, ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(command);

        // Assert
        await act.Should().ThrowAsync<Exception>();
        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
