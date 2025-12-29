using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class TachesControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private TachesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new TachesController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task CreerTache_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var command = new CreerTacheCommand
        {
            Titre = "Ma tâche",
            Description = "Desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreateurID = Guid.NewGuid()
        };

        var created = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = command.Titre,
            Description = command.Description,
            Statut = command.Statut,
            Criticite = command.Criticite,
            Type = command.Type,
            Categorie = command.Categorie
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerTache(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererLienTacheId_Should_Send_Query_And_Return_Ok_With_LienTache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var lien = new LienTache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererTacheByIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _controller.RecupererLienTacheId(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(lien);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererTacheByIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerLienTaches_Should_Build_Filtre_And_Send_Query_And_Return_List()
    {
        // Arrange
        Guid? coucheMetierId = Guid.NewGuid();
        LienTacheCoucheMetier? coucheMetier = LienTacheCoucheMetier.Dossier;
        Guid? createurId = Guid.NewGuid();
        var tacheFiltre = new TacheFiltre
        {
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var expected = new List<LienTache>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienTacheModule.ModuleTaches,
                CoucheMetier = LienTacheCoucheMetier.Dossier,
                CoucheMetierId = coucheMetierId ?? Guid.Empty
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerLiensTachesQuery>(q =>
                    q.Filtre != null &&
                    q.Filtre.CoucheMetierId == coucheMetierId &&
                    q.Filtre.CoucheMetier == coucheMetier &&
                    q.Filtre.CreateurId == createurId &&
                    q.Filtre.TacheFiltre == tacheFiltre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerLienTaches(
            coucheMetierId,
            coucheMetier,
            createurId,
            tacheFiltre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerLiensTachesQuery>(q =>
                    q.Filtre != null &&
                    q.Filtre.CoucheMetierId == coucheMetierId &&
                    q.Filtre.CoucheMetier == coucheMetier &&
                    q.Filtre.CreateurId == createurId &&
                    q.Filtre.TacheFiltre == tacheFiltre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerTaches_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TacheFiltre
        {
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            Titre = "abc"
        };

        var expected = new List<Tache>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Titre = "abc",
                Statut = TacheStatut.Brouillon,
                Criticite = TacheCriticite.Normal,
                Type = TacheType.Etude,
                Categorie = TacheCategorie.Production
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTachesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTaches(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTachesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTache_Should_Send_Command_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tache = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "modifiée",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var command = new ModifierTacheCommand
        {
            Tache = tache
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tache);

        // Act
        var result = await _controller.ModifierTache(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(tache);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task AffecterTache_Should_Send_Command_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var command = new AffecterTacheCommand
        {
            TacheId = id,
            PersonneAffecteeId = Guid.NewGuid()
        };

        var updated = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            PersonneAffecteeId = command.PersonneAffecteeId,
            Titre = "affectée",
            Statut = TacheStatut.EnCours,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);

        // Act
        var result = await _controller.AffecterTache(id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(updated);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task TraiterTache_Should_Send_Command_With_Id_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var tache = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.EnCours,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<TraiterTacheCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(tache);

        // Act
        var result = await _controller.TraiterTache(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(tache);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<TraiterTacheCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SuspendreTache_Should_Send_Command_With_Id_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var tache = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.EnAttente,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SuspendreTacheCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(tache);

        // Act
        var result = await _controller.SuspendreTache(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(tache);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SuspendreTacheCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RestaurerTache_Should_Send_Cascade_Command_With_Id_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var restored = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RestaurerTacheCascadeCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(restored);

        // Act
        var result = await _controller.RestaurerTache(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(restored);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RestaurerTacheCascadeCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerTache_Should_Send_Cascade_Command_With_Id_And_Return_Ok_With_Tache()
    {
        // Arrange
        var id = Guid.NewGuid();

        var deleted = new Tache
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerTacheCascadeCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleted);

        // Act
        var result = await _controller.SupprimerTache(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(deleted);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerTacheCascadeCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}