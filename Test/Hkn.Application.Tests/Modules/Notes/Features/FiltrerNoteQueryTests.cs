using FluentAssertions;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.Tests.Modules.Notes.Features;

[TestFixture]
public class FiltrerNotesQueryTests
{
    private Mock<INotesService> _notesServiceMock;
    private IMediator _mediator;

    [SetUp]
    public void Setup()
    {
        _notesServiceMock = new Mock<INotesService>();

        var services = new ServiceCollection();

        services.AddSingleton(_notesServiceMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FiltrerNotesQuery).Assembly));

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
