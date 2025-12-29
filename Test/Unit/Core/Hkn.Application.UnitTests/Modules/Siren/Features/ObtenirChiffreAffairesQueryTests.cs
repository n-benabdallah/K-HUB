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
public class ObtenirChiffreAffairesQueryTests
{
    private Mock<ISirenService> _sirenServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void Setup()
    {
        _sirenServiceMock = new Mock<ISirenService>();

        var services = new ServiceCollection();

        // === LoggerFactory (comme dans les autres tests Application) ===
        var loggerFactory = LoggerFactory.Create(builder => { /* pas obligé d’ajouter une sortie */ });
        services.AddSingleton(loggerFactory);

        // ISirenService mocké
        services.AddSingleton(_sirenServiceMock.Object);

        // Handlers MediatR de l’assembly Application (Siren)
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ObtenirChiffreAffairesQuery).Assembly));

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }


    [Test]
    public async Task Handle_Should_Return_Finance_For_Given_Year()
    {
        // ARRANGE
        var siren = "123456789";
        var finances = new List<FinanceParAnnee>
        {
            new() { Annee = 2020, ChiffreAffaire = 100_000 },
            new() { Annee = 2021, ChiffreAffaire = 200_000 },
        };

        _sirenServiceMock
            .Setup(s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(finances);

        var query = new ObtenirChiffreAffairesQuery(siren, "2021");

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Annee.Should().Be(2021);
        result.ChiffreAffaire.Should().Be(200_000);

        _sirenServiceMock.Verify(
            s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Handle_With_Dernier_Should_Return_Finance_With_Max_Year()
    {
        // ARRANGE
        var siren = "123456789";
        var finances = new List<FinanceParAnnee>
        {
            new() { Annee = 2019, ChiffreAffaire = 50_000 },
            new() { Annee = 2021, ChiffreAffaire = 200_000 },
            new() { Annee = 2020, ChiffreAffaire = 100_000 },
        };

        _sirenServiceMock
            .Setup(s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(finances);

        var query = new ObtenirChiffreAffairesQuery(siren, "dernier");

        // ACT
        var result = await _mediator.Send(query);

        // ASSERT
        result.Should().NotBeNull();
        result.Annee.Should().Be(2021);
        result.ChiffreAffaire.Should().Be(200_000);
    }

    [Test]
    public async Task Handle_Should_Throw_When_Finances_Are_Null()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<FinanceParAnnee>?)null);

        var query = new ObtenirChiffreAffairesQuery(siren, "dernier");

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task Handle_Should_Throw_When_Year_Is_Invalid()
    {
        // ARRANGE
        var siren = "123456789";

        _sirenServiceMock
            .Setup(s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<FinanceParAnnee>());

        var query = new ObtenirChiffreAffairesQuery(siren, "abc"); // pas une année

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("L'année donnée n'est pas valable");
    }

    [Test]
    public async Task Handle_Should_Throw_When_Year_Not_Found_In_Finances()
    {
        // ARRANGE
        var siren = "123456789";
        var finances = new List<FinanceParAnnee>
        {
            new() { Annee = 2020, ChiffreAffaire = 100_000 }
        };

        _sirenServiceMock
            .Setup(s => s.GetFinancesAsync(siren, It.IsAny<CancellationToken>()))
            .ReturnsAsync(finances);

        var query = new ObtenirChiffreAffairesQuery(siren, "2021");

        // ACT
        Func<Task> act = () => _mediator.Send(query);

        // ASSERT
        await act.Should().ThrowAsync<InvalidOperationException>();
        // (c’est ce que fait .First(...) quand rien ne matche)
    }
}
