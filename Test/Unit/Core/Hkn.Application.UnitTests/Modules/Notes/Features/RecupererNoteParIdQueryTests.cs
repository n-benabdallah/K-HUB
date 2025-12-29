using FluentAssertions;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class RecupererNoteParIdQueryTests
{
    private Mock<ILiensNotesService> _liensNotesServiceMock = null!;
    private Mock<INotesService> _notesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensNotesServiceMock = new Mock<ILiensNotesService>();
        _notesServiceMock = new Mock<INotesService>();

        var services = new ServiceCollection();
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddSingleton(_notesServiceMock.Object);

        services.AddLogging(b =>
            b.AddFilter("LuckyPennySoftware.MediatR.License", LogLevel.None)); // optionnel

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(RecupererNoteParIdQuery).Assembly);
            cfg.LicenseKey = Environment.GetEnvironmentVariable("MEDIATR_LICENSE_KEY") ?? "DEV-KEY";
        });

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task RecupererNoteParId_Should_Return_LienNote_With_Note()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = id, ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note { Id = id, ModuleId = moduleId });

        // Act
        var result = await _mediator.Send(new RecupererNoteParIdQuery { Id = id });

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(id);
        result.Note.Should().NotBeNull();
        result.Note!.Id.Should().Be(id);
    }

    [Test]
    public async Task RecupererNoteParId_When_LienNote_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Lien de note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new RecupererNoteParIdQuery { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();
        _notesServiceMock.Verify(
            x => x.GetNoteByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RecupererNoteParId_When_Note_Not_Found_Should_Propagate_Exception()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        _liensNotesServiceMock
            .Setup(x => x.GetLienNoteByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = id, ModuleId = moduleId });

        _notesServiceMock
            .Setup(x => x.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Note introuvable"));

        // Act
        Func<Task> act = async () =>
            await _mediator.Send(new RecupererNoteParIdQuery { Id = id });

        // Assert
        await act.Should().ThrowAsync<Exception>();
    }
}
