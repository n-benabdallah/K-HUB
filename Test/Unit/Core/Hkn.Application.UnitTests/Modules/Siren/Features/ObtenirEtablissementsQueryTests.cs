using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.UnitTests.Modules.Siren.Features;

[TestFixture]
public class ObtenirEtablissementsQueryTests
{
    private Mock<ISirenService> _sirenServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _sirenServiceMock = new Mock<ISirenService>();

        var services = new ServiceCollection();

        // LoggerFactory requis par MediatR (comme dans tes autres tests Application)
        var loggerFactory = LoggerFactory.Create(builder => { });
        services.AddSingleton(loggerFactory);

        // ISirenService mocké
        services.AddSingleton(_sirenServiceMock.Object);

        // Enregistre les handlers de l’assembly contenant ObtenirEtablissementsQuery
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirEtablissementsQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_Etablissements_When_Service_Returns_List()
    {
        // ARRANGE
        var siren = "123456789";

        var etablissements = new List<Etablissement>
        {
            new()
            {
                Siret = "12345678900010",
                NomCommercial = "Agence Paris"
            },
            new()
            {
                Siret = "12345678900028",
                NomCommercial = "Agence Lyon",
            }
        };

        _sirenServiceMock
            .Setup(s => s.GetEtablissementsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(etablissements);

        var query = new ObtenirEtablissementsQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeSameAs(etablissements);

        _sirenServiceMock.Verify(
            s => s.GetEtablissementsAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Return_Empty_List_When_Service_Returns_Empty_List()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetEtablissementsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Etablissement>());

        var query = new ObtenirEtablissementsQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().BeEmpty();

        _sirenServiceMock.Verify(
            s => s.GetEtablissementsAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetEtablissementsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<Etablissement>?)null);

        var query = new ObtenirEtablissementsQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
