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
public class FiltrerLiensTachesQueryTests
{
    private Mock<ILiensTachesService> _liensTachesServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _liensTachesServiceMock = new Mock<ILiensTachesService>();

        var services = new ServiceCollection();

        // LoggerFactory requis par MediatR (LicenseAccessor)
        var loggerFactory = LoggerFactory.Create(builder => { });
        services.AddSingleton<ILoggerFactory>(loggerFactory);

        services.AddSingleton(_liensTachesServiceMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FiltrerLiensTachesQuery).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task FiltrerLiensTaches_Should_Return_List_From_Service()
    {
        // Arrange
        var filtre = new LienTacheFiltre();

        var liens = new List<LienTache>
        {
            new LienTache { Id = Guid.NewGuid(), ModuleId = Guid.NewGuid() }
        };

        _liensTachesServiceMock
            .Setup(x => x.FilterLiensTachesAsync(filtre, It.IsAny<CancellationToken>()))
            .ReturnsAsync(liens);

        var query = new FiltrerLiensTachesQuery { Filtre = filtre };

        // Act
        var result = await _mediator.Send(query);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Id.Should().Be(liens[0].Id);

        _liensTachesServiceMock.Verify(
            x => x.FilterLiensTachesAsync(filtre, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}