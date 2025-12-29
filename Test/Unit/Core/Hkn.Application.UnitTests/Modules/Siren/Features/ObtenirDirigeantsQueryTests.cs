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
public class ObtenirDirigeantsQueryTests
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

        // Enregistre les handlers de l’assembly de la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirDirigeantsQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Return_Dirigeants_When_Service_Returns_List()
    {
        // ARRANGE
        var siren = "123456789";

        var dirigeants = new List<Dirigeant>
        {
            new()
            {
                TypeDirigeant = "PDG",
                Qualite = "Président",
                PersonnePhysique = new PersonnePhysique
                {
                    Nom = "DOE",
                    Prenoms = "John"
                }
            },
            new()
            {
                TypeDirigeant = "DG",
                Qualite = "Directeur général",
                PersonneMorale = new PersonneMorale
                {
                    Siren = "987654321",
                    Denomination = "Holding Hoken"
                }
            }
        };

        _sirenServiceMock
            .Setup(s => s.GetDirigeantsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dirigeants);

        var query = new ObtenirDirigeantsQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeSameAs(dirigeants);

        _sirenServiceMock.Verify(
            s => s.GetDirigeantsAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Return_Empty_List_When_Service_Returns_Empty_List()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetDirigeantsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Dirigeant>());

        var query = new ObtenirDirigeantsQuery(siren);

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Should().BeEmpty();

        _sirenServiceMock.Verify(
            s => s.GetDirigeantsAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Service_Returns_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetDirigeantsAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<Dirigeant>?)null);

        var query = new ObtenirDirigeantsQuery(siren);

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
