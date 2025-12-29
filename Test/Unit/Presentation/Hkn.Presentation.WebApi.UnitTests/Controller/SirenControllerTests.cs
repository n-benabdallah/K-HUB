using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class SirenControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private SirenController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new SirenController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task ObtenirInfosSociete_Should_Send_Query_And_Return_Ok_With_Societe()
    {
        // Arrange
        var siren = "123456789";
        var societe = new Societe { Siren = siren };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirSocieteQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(societe);

        // Act
        var result = await _controller.ObtenirInfosSociete(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(societe);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirSocieteQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ObtenirSiege_Should_Send_Query_And_Return_Ok_With_Siege()
    {
        // Arrange
        var siren = "123456789";
        var siege = new Siege { Siret = "12345678900019" };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirSiegeQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(siege);

        // Act
        var result = await _controller.ObtenirSiege(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(siege);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirSiegeQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ObtenirDirigeants_Should_Send_Query_And_Return_Ok_With_List_Of_Dirigeants()
    {
        // Arrange
        var siren = "123456789";
        var dirigeants = new List<Dirigeant>
        {
            new() { Qualite = "Gérant" }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirDirigeantsQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(dirigeants);

        // Act
        var result = await _controller.ObtenirDirigeants(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(dirigeants);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirDirigeantsQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task EntrepriseFermee_Should_Send_Query_And_Return_Ok_With_Bool()
    {
        // Arrange
        var siren = "123456789";
        const bool fermee = true;

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SocieteEstFermeeQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(fermee);

        // Act
        var result = await _controller.EntrepriseFermee(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(fermee);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SocieteEstFermeeQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CoodonneesPostales_Should_Send_Query_And_Return_Ok_With_Coordonnees()
    {
        // Arrange
        var siren = "123456789";
        var coord = new CoordonneesPostales
        {
            CodePostal = "75002",
            LibelleCommune = "PARIS"
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirCoordonneesPostalesQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(coord);

        // Act
        var result = await _controller.CoodonneesPostales(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(coord);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirCoordonneesPostalesQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ObtenirEtablissements_Should_Send_Query_And_Return_Ok_With_List_Of_Etablissements()
    {
        // Arrange
        var siren = "123456789";
        var etablissements = new List<Etablissement>
        {
            new() { Siret = "12345678900019", EstSiege = true },
            new() { Siret = "12345678900027", EstSiege = false }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirEtablissementsQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(etablissements);

        // Act
        var result = await _controller.ObtenirEtablissements(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(etablissements);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirEtablissementsQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ObtenirDernierChiffreAffaires_Should_Send_Query_With_Siren_And_Annee_And_Return_Ok()
    {
        // Arrange
        var siren = "123456789";
        var annee = "2021";

        var finance = new FinanceParAnnee
        {
            Annee = 2021,
            ChiffreAffaire = 1_000_000
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirChiffreAffairesQuery>(q => q.Siren == siren && q.Annee == annee),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(finance);

        // Act
        var result = await _controller.ObtenirDernierChiffreAffaires(siren, annee);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(finance);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirChiffreAffairesQuery>(q => q.Siren == siren && q.Annee == annee),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ObtenirEffectif_Should_Send_Query_And_Return_Ok_With_Effectif()
    {
        // Arrange
        var siren = "123456789";
        var effectif = new EffectifSalarie
        {
            TrancheEffectif = "01",
            Annee = 2022
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<ObtenirEffectifQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(effectif);

        // Act
        var result = await _controller.ObtenirEffectif(siren);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(effectif);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<ObtenirEffectifQuery>(q => q.Siren == siren),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
