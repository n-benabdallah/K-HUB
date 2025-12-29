using FluentAssertions;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class RecupererLienTacheSuppressionTokenQueryTests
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
            cfg.RegisterServicesFromAssembly(typeof(RecupererLienTacheSuppressionTokenQuery).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Test]
    public async Task RecupererLienTacheSuppressionToken_Should_Return_Token_From_Service()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expectedToken = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheSuppressionTokenAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedToken);

        var query = new RecupererLienTacheSuppressionTokenQuery { Id = id };

        // Act
        var result = await _mediator.Send(query);

        // Assert
        result.Should().Be(expectedToken);

        _liensTachesServiceMock.Verify(
            x => x.GetLienTacheSuppressionTokenAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererLienTacheSuppressionToken_When_No_Token_Should_Return_Null()
    {
        // Arrange
        var id = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheSuppressionTokenAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var query = new RecupererLienTacheSuppressionTokenQuery { Id = id };

        // Act
        var result = await _mediator.Send(query);

        // Assert
        result.Should().BeNull();

        _liensTachesServiceMock.Verify(
            x => x.GetLienTacheSuppressionTokenAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}