using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Moq;
using NUnit.Framework;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class NotesControllerIntegrationTests
{
    private NotesApiFactory _factory = null!;
    private HttpClient _client = null!;
    private Mock<IMediator> _mediatorMock = null!;

    // Options JSON alignées avec la config de ta WebApi (enums en string)
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        opts.Converters.Add(new JsonStringEnumConverter());
        return opts;
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new NotesApiFactory();
        _client = _factory.CreateClient();
        _mediatorMock = _factory.MediatorMock;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        _mediatorMock.Reset();
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task POST_api_Notes_Should_Bind_Command_And_Return_Created()
    {
        // Arrange
        var expectedNote = new Note
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "integration test"
        };

        CreerNoteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreerNoteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Note>, CancellationToken>((req, _) =>
            {
                sentCommand = (CreerNoteCommand)req;
            })
            .ReturnsAsync(expectedNote);

        var command = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "integration test",
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Notes", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var note = await response.Content.ReadFromJsonAsync<Note>(JsonOptions);
        note.Should().NotBeNull();
        note!.Should().BeEquivalentTo(expectedNote);

        // Vérifie que le model binding a bien produit un CreerNoteCommand
        sentCommand.Should().NotBeNull();
        sentCommand!.Commentaire.Should().Be(command.Commentaire);
        sentCommand.Statut.Should().Be(command.Statut);
        sentCommand.Criticite.Should().Be(command.Criticite);
        sentCommand.Visibilite.Should().Be(command.Visibilite);
        sentCommand.Module.Should().Be(command.Module);
        sentCommand.CoucheMetier.Should().Be(command.CoucheMetier);
        sentCommand.CoucheMetierId.Should().Be(command.CoucheMetierId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<CreerNoteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Notes_id_Should_Call_Query_And_Return_LienNote()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new LienNote
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        RecupererNoteParIdQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RecupererNoteParIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<LienNote>, CancellationToken>((req, _) =>
            {
                sentQuery = (RecupererNoteParIdQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.GetAsync($"/api/Notes/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var lien = await response.Content.ReadFromJsonAsync<LienNote>(JsonOptions);
        lien.Should().NotBeNull();
        lien!.Should().BeEquivalentTo(expected);

        // Vérifie que l'id route est bien passé à la query
        sentQuery.Should().NotBeNull();
        sentQuery!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RecupererNoteParIdQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task PUT_api_Notes_id_Should_Bind_ModifierNoteCommand_And_Return_Note()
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

        var command = new ModifierNoteCommand { Note = note };

        ModifierNoteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ModifierNoteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Note>, CancellationToken>((req, _) =>
            {
                sentCommand = (ModifierNoteCommand)req;
            })
            .ReturnsAsync(note);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/Notes/{note.Id}", command);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returnedNote = await response.Content.ReadFromJsonAsync<Note>(JsonOptions);
        returnedNote.Should().NotBeNull();
        returnedNote!.Should().BeEquivalentTo(note);

        // Vérifie que le body a été bindé en ModifierNoteCommand
        sentCommand.Should().NotBeNull();
        sentCommand!.Note.Should().NotBeNull();
        sentCommand.Note!.Id.Should().Be(note.Id);
        sentCommand.Note.Commentaire.Should().Be(note.Commentaire);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<ModifierNoteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DELETE_api_Notes_id_Should_Call_SupprimerNoteCommand_And_Return_Note()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        SupprimerNoteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SupprimerNoteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Note>, CancellationToken>((req, _) =>
            {
                sentCommand = (SupprimerNoteCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.DeleteAsync($"/api/Notes/{id}");

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var returned = await response.Content.ReadFromJsonAsync<Note>(JsonOptions);
        returned.Should().NotBeNull();
        returned!.Should().BeEquivalentTo(expected);

        // Vérifie que l'id de route est passé au command handler
        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<SupprimerNoteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Notes_filtrer_Should_Bind_NoteFiltre_From_Query_And_Return_Notes()
    {
        // Arrange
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

        FiltrerNotesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerNotesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Note>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerNotesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Notes/filtrer" +
            "?Statut=Brouillon" +
            "&Criticite=Normal" +
            "&Visibilite=General" +
            "&Commentaire=abc";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var notes = await response.Content.ReadFromJsonAsync<List<Note>>(JsonOptions);
        notes.Should().NotBeNull();
        notes!.Should().BeEquivalentTo(expected);

        // Vérifie le binding de NoteFiltre
        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.Statut.Should().Be(NoteStatut.Brouillon);
        sentQuery.Filtre.Criticite.Should().Be(NoteCriticite.Normal);
        sentQuery.Filtre.Visibilite.Should().Be(NoteVisibilite.General);
        sentQuery.Filtre.Commentaire.Should().Be("abc");

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerNotesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GET_api_Notes_filtrer_liens_Should_Bind_All_Query_Params_And_Return_Liens()
    {
        // Arrange
        var coucheMetierId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var expected = new List<LienNote>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Module = LienNoteModule.ModuleNotes,
                CoucheMetier = LienNoteCoucheMetier.Dossier,
                CoucheMetierId = coucheMetierId
            }
        };

        FiltrerLiensNotesQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerLiensNotesQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<LienNote>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerLiensNotesQuery)req;
            })
            .ReturnsAsync(expected);

        var url =
            "/api/Notes/filtrer-liens" +
            $"?coucheMetierId={coucheMetierId}" +
            $"&coucheMetier={LienNoteCoucheMetier.Dossier}" +
            $"&utilisateurId={userId}" +
            "&Statut=Brouillon" +
            "&Criticite=Normal" +
            "&Visibilite=General" +
            "&Commentaire=abc";

        // Act
        var response = await _client.GetAsync(url);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var liens = await response.Content.ReadFromJsonAsync<List<LienNote>>(JsonOptions);
        liens.Should().NotBeNull();
        liens!.Should().BeEquivalentTo(expected);

        // Vérifie le filtre construit côté controller
        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().NotBeNull();
        sentQuery.Filtre!.CoucheMetierId.Should().Be(coucheMetierId);
        sentQuery.Filtre.CoucheMetier.Should().Be(LienNoteCoucheMetier.Dossier);
        sentQuery.Filtre.CreateurId.Should().Be(userId);
        sentQuery.Filtre.NoteFiltre.Should().NotBeNull();
        sentQuery.Filtre.NoteFiltre!.Statut.Should().Be(NoteStatut.Brouillon);
        sentQuery.Filtre.NoteFiltre.Criticite.Should().Be(NoteCriticite.Normal);
        sentQuery.Filtre.NoteFiltre.Visibilite.Should().Be(NoteVisibilite.General);
        sentQuery.Filtre.NoteFiltre.Commentaire.Should().Be("abc");

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerLiensNotesQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Notes_id_publier_Should_Call_PublierNoteCommand_And_Return_Note()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Publie,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        PublierNoteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<PublierNoteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Note>, CancellationToken>((req, _) =>
            {
                sentCommand = (PublierNoteCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Notes/{id}/publier", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var note = await response.Content.ReadFromJsonAsync<Note>(JsonOptions);
        note.Should().NotBeNull();
        note!.Should().BeEquivalentTo(expected);

        // Vérifie que l'id de route a bien été mis dans la commande
        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<PublierNoteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task POST_api_Notes_id_restaurer_Should_Call_RestaurerNoteCommand_And_Return_Note()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = new Note
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        RestaurerNoteCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RestaurerNoteCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Note>, CancellationToken>((req, _) =>
            {
                sentCommand = (RestaurerNoteCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var response = await _client.PostAsync($"/api/Notes/{id}/restaurer", content: null);

        // Assert HTTP
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var note = await response.Content.ReadFromJsonAsync<Note>(JsonOptions);
        note.Should().NotBeNull();
        note!.Should().BeEquivalentTo(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.Id.Should().Be(id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<RestaurerNoteCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
