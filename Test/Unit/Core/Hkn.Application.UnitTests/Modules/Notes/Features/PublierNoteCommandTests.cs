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
public class PublierNoteCommandTests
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
            cfg.AddMaps(typeof(PublierNoteCommand).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_notesServiceMock.Object);
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(PublierNoteCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task PublierNote_Should_Set_Statut_To_Publie_And_Set_PublicationDate_If_Null()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note
            {
                Id = id,
                ModuleId = moduleId,
                Statut = NoteStatut.Brouillon,
                PublicationDate = null
            });

        _notesServiceMock
            .Setup(x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Note n, CancellationToken _) => n);

        // Act
        var result = await _mediator.Send(new PublierNoteCommand { Id = id });

        // Assert
        result.Statut.Should().Be(NoteStatut.Publie);
        result.PublicationDate.Should().NotBeNull();

        _notesServiceMock.Verify(
            x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PublierNote_Should_Not_Overwrite_Existing_PublicationDate()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var existingPublicationDate = DateTimeOffset.UtcNow.AddDays(-5);

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note
            {
                Id = id,
                ModuleId = moduleId,
                Statut = NoteStatut.Publie,
                PublicationDate = existingPublicationDate
            });

        _notesServiceMock
            .Setup(x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Note n, CancellationToken _) => n);

        // Act
        var result = await _mediator.Send(new PublierNoteCommand { Id = id });

        // Assert
        result.Statut.Should().Be(NoteStatut.Publie);
        result.PublicationDate.Should().Be(existingPublicationDate);

        _notesServiceMock.Verify(
            x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PublierNote_When_LienNote_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new PublierNoteCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _notesServiceMock.Verify(
            x => x.GetNoteByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _notesServiceMock.Verify(
            x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task PublierNote_When_Note_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new PublierNoteCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();

        _notesServiceMock.Verify(
            x => x.UpdateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
