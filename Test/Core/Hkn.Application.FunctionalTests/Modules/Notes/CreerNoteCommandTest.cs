using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using static Hkn.FunctionalTests.Core.TestSetUp;

namespace Hkn.Application.FunctionalTests.Modules.Notes;
public class CreerNoteCommandTest
{

    //[Test]
    //public async Task Should_CreerNote()
    //{
    //    CreerNoteCommand command = new CreerNoteCommand
    //    {
    //        Statut = NoteStatut.Brouillon,
    //        Criticite = NoteCriticite.Normal,
    //        Visibilite = NoteVisibilite.Interne,
    //        Commentaire = "Commentaire pour le test",
    //        CreateurId = Guid.NewGuid(),
    //        CoucheMetier = LiaisonNoteCoucheMetier.Dossier,
    //        CoucheMetierId = Guid.NewGuid(),
    //        ExterneSysteme = LiaisonNoteExterneSysteme.ModuleNotes
    //    };

    //    Note note = await SendAsync(command);

    //    LiaisonNote result = await SendAsync(new RecupererNoteIdQuery() { Id = note.Id });

    //    _ = result.Should().NotBeNull();
    //    _ = result.Id.Should().Be(note.Id);
    //    _ = result.Note.Should().NotBeNull();
    //    _ = result.Note.Statut.Should().Be(command.Statut);
    //    _ = result.Note.Visibilite.Should().Be(command.Visibilite);
    //    _ = result.Note.Criticite.Should().Be(command.Criticite);
    //    _ = result.Note.Commentaire.Should().Be(command.Commentaire);
    //    _ = result.CreateurId.Should().Be(command.CreateurId);
    //    _ = result.CoucheMetier.Should().Be(command.CoucheMetier);
    //    _ = result.CoucheMetierId.Should().Be(command.CoucheMetierId);
    //    _ = result.ExterneSysteme.Should().Be(command.ExterneSysteme);
    //    _ = result.CreationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    //    _ = result.ModificationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    //}

}
