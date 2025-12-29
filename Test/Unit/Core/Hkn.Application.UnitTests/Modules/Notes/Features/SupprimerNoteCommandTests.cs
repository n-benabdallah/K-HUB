using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class SupprimerNoteCommandTests
{
    private Mock<INotesService> _notesServiceMock = null!;
    private Mock<ILiensNotesService> _liensNotesServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _notesServiceMock = new Mock<INotesService>();
        _liensNotesServiceMock = new Mock<ILiensNotesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(SupprimerNoteCommand).Assembly);
        }, loggerFactory).CreateMapper();

        var services = new ServiceCollection();
        services.AddSingleton(mapper);
        services.AddSingleton(loggerFactory);
        services.AddSingleton(_notesServiceMock.Object);
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SupprimerNoteCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task SupprimerNote_Should_Mark_Note_As_Deleted()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = id, ModuleId = moduleId });

        // IMPORTANT : fournir la note au handler
        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note
            {
                Id = id,
                ModuleId = moduleId
            });

        _notesServiceMock
            .Setup(x => x.DeleteNoteAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note
            {
                Id = id,
                ModuleId = moduleId
            });

        _liensNotesServiceMock
            .Setup(x => x.DeleteLienNoteAsync(id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = id, ModuleId = moduleId });

        // Act
        var result = await _mediator.Send(new SupprimerNoteCommand { Id = id });

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(id);

        _notesServiceMock.Verify(
            x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _notesServiceMock.Verify(
            x => x.DeleteNoteAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _liensNotesServiceMock.Verify(
            x => x.DeleteLienNoteAsync(id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Test]
    public async Task SupprimerNote_When_LienNote_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new SupprimerNoteCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();
        _notesServiceMock.Verify(
            x => x.DeleteNoteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _liensNotesServiceMock.Verify(
            x => x.DeleteLienNoteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task SupprimerNote_When_Note_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = id, ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.DeleteNoteAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new SupprimerNoteCommand { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();
        _liensNotesServiceMock.Verify(
            x => x.DeleteLienNoteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
