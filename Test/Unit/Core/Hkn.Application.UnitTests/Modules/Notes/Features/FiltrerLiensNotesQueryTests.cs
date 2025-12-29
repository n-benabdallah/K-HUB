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
public class FiltrerLiensNotesQueryTests
{
    private Mock<ILiensNotesService> _liensNotesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensNotesServiceMock = new Mock<ILiensNotesService>();

        var services = new ServiceCollection();
        services.AddSingleton(_liensNotesServiceMock.Object);

        services.AddLogging(b =>
            b.AddFilter("LuckyPennySoftware.MediatR.License", LogLevel.None)); // optionnel

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<FiltrerLiensNotesQuery>();
            cfg.LicenseKey = Environment.GetEnvironmentVariable("MEDIATR_LICENSE_KEY") ?? "DEV-KEY";
        });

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
