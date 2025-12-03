using FluentAssertions;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.Tests.Modules.Notes.Features;

[TestFixture]
public class FiltrerLiensNotesQueryTests
{
    private Mock<ILiensNotesService> _liensNotesServiceMock;
    private IMediator _mediator;

    [SetUp]
    public void Setup()
    {
        _liensNotesServiceMock = new Mock<ILiensNotesService>();

        var services = new ServiceCollection();
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FiltrerLiensNotesQuery).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerLiensNotes_Should_Return_List()
    {
        var filtre = new LienNoteFiltre();

        _liensNotesServiceMock
            .Setup(x => x.FilterLiensNotesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<LienNote> { new LienNote() });

        var result = await _mediator.Send(new FiltrerLiensNotesQuery { Filtre = filtre });

        result.Should().HaveCount(1);
    }
}
