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
public class FiltrerNotesQueryTests
{
    private Mock<INotesService> _notesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _notesServiceMock = new Mock<INotesService>();

        var services = new ServiceCollection();
        services.AddSingleton(_notesServiceMock.Object);

        services.AddLogging(b =>
            b.AddFilter("LuckyPennySoftware.MediatR.License", LogLevel.None)); // optionnel

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<FiltrerNotesQuery>();
            cfg.LicenseKey = Environment.GetEnvironmentVariable("MEDIATR_LICENSE_KEY") ?? "DEV-KEY";
        });

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerNotes_Should_Return_List()
    {
        var filtre = new NoteFiltre();

        _notesServiceMock
            .Setup(x => x.FilterNotesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Note> { new Note() });

        var result = await _mediator.Send(new FiltrerNotesQuery { Filtre = filtre });

        result.Should().HaveCount(1);
    }
}
