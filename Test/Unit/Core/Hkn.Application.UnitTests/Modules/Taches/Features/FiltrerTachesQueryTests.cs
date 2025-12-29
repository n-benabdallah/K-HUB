using FluentAssertions;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class FiltrerTachesQueryTests
{
    private Mock<ITachesService> _tachesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _tachesServiceMock = new Mock<ITachesService>();

        var services = new ServiceCollection();

        // LoggerFactory requis par MediatR (LicenseAccessor)
        var loggerFactory = LoggerFactory.Create(builder => { });
        services.AddSingleton<ILoggerFactory>(loggerFactory);

        services.AddSingleton(_tachesServiceMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FiltrerTachesQuery).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerTaches_Should_Return_List()
    {
        // Arrange
        var filtre = new TacheFiltre();

        _tachesServiceMock
            .Setup(x => x.FilterTachesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tache>
            {
                new Tache
                {
                    Titre = "Tâche filtrée"
                }
            });

        // Act
        var result = await _mediator.Send(new FiltrerTachesQuery { Filtre = filtre });

        // Assert
        result.Should().HaveCount(1);

        _tachesServiceMock.Verify(
            x => x.FilterTachesAsync(filtre, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}