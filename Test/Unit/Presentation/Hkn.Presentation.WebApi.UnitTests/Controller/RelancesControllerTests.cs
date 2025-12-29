using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class RelancesControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private RelancesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new RelancesController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    // --------------------------------------------------------------------
    // POST api/Relances  -> CreerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task CreerRelance_Should_Send_Command_And_Return_Ok_With_Relance()
    {
        // Arrange
        var command = new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(30),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances
        };

        var created = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = command.Statut,
            Type = command.Type,
            Frequence = command.Frequence,
            Methode = command.Methode,
            DebutDate = command.DebutDate,
            FinDate = command.FinDate
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.CreerRelance(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/{id}  -> RecupererRelanceId
    // --------------------------------------------------------------------

    [Test]
    public async Task RecupererRelanceId_Should_Send_Query_And_Return_Ok_With_Relance()
    {
        // Arrange
        var id = Guid.NewGuid();

        var relance = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(10)
        };

        var lien = new LienRelance
        {
            Id = id,
            ModuleId = relance.ModuleId,
            Module = LienRelanceModule.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Relance = relance
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererRelanceParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _controller.RecupererRelanceId(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(relance);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererRelanceParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/filtrer-liens  -> FiltrerLiensRelances
    // --------------------------------------------------------------------

    [Test]
    public async Task FiltrerLiensRelances_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new LienRelanceFiltre
        {
            CoucheMetierId = Guid.NewGuid(),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            SuppressionToken = Guid.NewGuid(),
            RelanceFiltre = new RelanceFiltre
            {
                Statut = RelanceStatut.Prevu,
                Type = RelanceType.Paiement,
                Frequence = RelanceFrequence.Quotidien,
                Methode = RelanceMethode.Mail
            }
        };

        var expected = new List<LienRelance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienRelanceModule.ModuleRelances,
                CoucheMetier = filtre.CoucheMetier!.Value,
                CoucheMetierId = filtre.CoucheMetierId!.Value
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerLiensRelancesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerLiensRelances(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerLiensRelancesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GET api/Relances/filtrer  -> FiltrerRelances
    // --------------------------------------------------------------------

    [Test]
    public async Task FiltrerRelances_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new RelanceFiltre
        {
            Statut = RelanceStatut.Prevu,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Quotidien,
            Methode = RelanceMethode.Mail
        };

        var expected = new List<Relance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Statut = RelanceStatut.Prevu,
                Type = RelanceType.Paiement,
                Frequence = RelanceFrequence.Quotidien,
                Methode = RelanceMethode.Mail,
                DebutDate = DateTimeOffset.Now.AddDays(1),
                FinDate = DateTimeOffset.Now.AddDays(5)
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerRelancesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerRelances(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerRelancesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/reprogrammer  -> ReprogrammerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task ReprogrammerRelance_Should_Send_Command_And_Return_Ok_With_Relance()
    {
        // Arrange
        var relanceToReprogram = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Prevu,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(5),
            FinDate = DateTimeOffset.Now.AddMonths(3)
        };

        var command = new ReprogrammerRelanceCommand
        {
            Relance = relanceToReprogram
        };

        var reprogrammed = new Relance
        {
            Id = relanceToReprogram.Id,
            ModuleId = relanceToReprogram.ModuleId,
            Statut = RelanceStatut.Prevu,
            Type = relanceToReprogram.Type,
            Frequence = relanceToReprogram.Frequence,
            Methode = relanceToReprogram.Methode,
            DebutDate = relanceToReprogram.DebutDate.AddDays(1),
            FinDate = relanceToReprogram.FinDate.AddDays(1)
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reprogrammed);

        // Act
        var result = await _controller.ReprogrammerRelance(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(reprogrammed);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/envoyer  -> LancerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task LancerRelance_Should_Build_Command_From_Id_And_Return_Ok_With_Relance()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var executed = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.UniqueImmediat,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<LancerRelanceCommand>(c => c.ModuleId == moduleId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(executed);

        // Act
        var result = await _controller.LancerRelance(moduleId);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(executed);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<LancerRelanceCommand>(c => c.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/terminer  -> TerminerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task TerminerRelance_Should_Build_Command_From_Id_And_Return_Ok_With_Relance()
    {
        // Arrange
        var id = Guid.NewGuid();

        var terminated = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Termine,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(-10),
            FinDate = DateTimeOffset.Now
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<TerminerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(terminated);

        // Act
        var result = await _controller.TerminerRelance(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(terminated);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<TerminerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // POST api/Relances/{id}/annuler  -> AnnulerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task AnnulerRelance_Should_Build_Command_From_Id_And_Return_Ok_With_Relance()
    {
        // Arrange
        var id = Guid.NewGuid();

        var cancelled = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Annule,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now.AddDays(1),
            FinDate = DateTimeOffset.Now.AddDays(30)
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<AnnulerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cancelled);

        // Act
        var result = await _controller.AnnulerRelance(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(cancelled);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<AnnulerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // DELETE api/Relances/{id}  -> SupprimerRelance
    // --------------------------------------------------------------------

    [Test]
    public async Task SupprimerRelance_Should_Build_Command_From_Id_And_Return_Ok_With_Relance()
    {
        // Arrange
        var id = Guid.NewGuid();

        var deleted = new Relance
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.Cree,
            Type = RelanceType.Paiement,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now.AddDays(10)
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleted);

        // Act
        var result = await _controller.SupprimerRelance(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(deleted);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerRelanceCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
