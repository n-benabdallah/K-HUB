using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Mappings;
using Hkn.Application.Modules.Notes.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.UnitTests.Modules.Notes.Mappings;

[TestFixture]
public class NoteProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /*builder.AddConsole()*/);
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<NoteProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void CreerNoteCommand_Should_Map_To_Note()
    {
        // Arrange
        var cmd = new CreerNoteCommand
        {
            Commentaire = "Test commentaire",
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        // Act
        var note = _mapper.Map<Note>(cmd);

        // Assert
        note.Should().NotBeNull();
        note.Commentaire.Should().Be(cmd.Commentaire);
        note.Statut.Should().Be(cmd.Statut);
        note.Criticite.Should().Be(cmd.Criticite);
        note.Visibilite.Should().Be(cmd.Visibilite);

        // Champs ignorés explicitement dans le Profile
        note.Id.Should().Be(Guid.Empty);
        note.ModuleId.Should().Be(Guid.Empty);
        note.PublicationDate.Should().BeNull();
    }
}
