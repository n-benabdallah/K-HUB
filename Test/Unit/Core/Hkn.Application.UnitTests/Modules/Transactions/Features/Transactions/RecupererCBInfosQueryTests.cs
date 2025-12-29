using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class RecupererCBInfosQueryTests
{
    private IMediator _mediator = null!;
    private Mock<ICBInfosService> _cbInfosServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;

    [SetUp]
    public void SetUp()
    {
        _cbInfosServiceMock = new Mock<ICBInfosService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<RecupererCBInfosQuery>());

        // Injections des mocks
        services.AddScoped(_ => _cbInfosServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);
        services.AddScoped(_ => _mapperMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GetCBInfosAsync_And_Return_Result()
    {
        // Arrange
        var alias = "ALIAS_TEST";
        var expectedCbInfos = (CBInfos)null!; // on ne crée pas l'objet pour éviter les required

        var cancellationToken = new CancellationTokenSource().Token;

        _cbInfosServiceMock
            .Setup(s => s.GetCBInfosAsync(
                alias,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedCbInfos);

        var query = new RecupererCBInfosQuery
        {
            Alias = alias
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedCbInfos));

        _cbInfosServiceMock.Verify(s =>
                s.GetCBInfosAsync(
                    alias,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
