using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class NotesControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private NotesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new NotesController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task CreerNote_Should_Send_Command_And_Return_CreatedAt()
    {
        // Arrange
        var command = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "test",
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes
        };

        var createdNote = new Note
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = command.Commentaire
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdNote);

        // Act
        var result = await _controller.CreerNote(command);

        // Assert
        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(NotesController.RecupererNoteId));
        created.Value.Should().BeSameAs(createdNote);
        created.RouteValues.Should().ContainKey("id");
        created.RouteValues!["id"].Should().Be(createdNote.Id);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererNoteId_Should_Send_Query_And_Return_Ok_With_LienNote()
    {
        // Arrange
        var id = Guid.NewGuid();

        var lien = new LienNote
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererNoteParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _controller.RecupererNoteId(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(lien);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererNoteParIdQuery>(q => q.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierNote_Should_Send_Command_And_Return_Ok_With_Note()
    {
        // Arrange
        var note = new Note
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Commentaire = "modified",
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        var command = new ModifierNoteCommand
        {
            Note = note
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);

        // Act
        var result = await _controller.ModifierNote(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(note);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerNote_Should_Send_Command_With_Id_And_Return_Ok_With_Note()
    {
        // Arrange
        var id = Guid.NewGuid();

        var deletedNote = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedNote);

        // Act
        var result = await _controller.SupprimerNote(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(deletedNote);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerLiensNotes_Should_Build_Filtre_And_Send_Query_And_Return_List()
    {
        // Arrange
        Guid? coucheMetierId = Guid.NewGuid();
        LienNoteCoucheMetier? coucheMetier = LienNoteCoucheMetier.Dossier;
        Guid? utilisateurId = Guid.NewGuid();
        var noteFiltre = new NoteFiltre
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal
        };

        var expected = new List<LienNote>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienNoteModule.ModuleNotes,
                CoucheMetier = LienNoteCoucheMetier.Dossier,
                CoucheMetierId = coucheMetierId ?? Guid.Empty
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerLiensNotesQuery>(q =>
                    q.Filtre != null &&
                    q.Filtre.CoucheMetierId == coucheMetierId &&
                    q.Filtre.CoucheMetier == coucheMetier &&
                    q.Filtre.CreateurId == utilisateurId &&
                    q.Filtre.NoteFiltre == noteFiltre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerLiensNotes(
            coucheMetierId,
            coucheMetier,
            utilisateurId,
            noteFiltre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerLiensNotesQuery>(q =>
                    q.Filtre != null &&
                    q.Filtre.CoucheMetierId == coucheMetierId &&
                    q.Filtre.CoucheMetier == coucheMetier &&
                    q.Filtre.CreateurId == utilisateurId &&
                    q.Filtre.NoteFiltre == noteFiltre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerNotes_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new NoteFiltre
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "abc"
        };

        var expected = new List<Note>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Statut = NoteStatut.Brouillon,
                Criticite = NoteCriticite.Normal,
                Visibilite = NoteVisibilite.General,
                Commentaire = "abc"
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerNotesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerNotes(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerNotesQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PublierNote_Should_Send_Command_With_Id_And_Return_Ok_With_Note()
    {
        // Arrange
        var id = Guid.NewGuid();

        var published = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Publie,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<PublierNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(published);

        // Act
        var result = await _controller.PublierNote(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(published);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<PublierNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RestaurerNoteId_Should_Send_Command_With_Id_And_Return_Ok_With_Note()
    {
        // Arrange
        var id = Guid.NewGuid();

        var restored = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RestaurerNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(restored);

        // Act
        var result = await _controller.RestaurerNoteId(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(restored);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RestaurerNoteCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
