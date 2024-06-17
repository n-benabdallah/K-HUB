using DotNet.Testcontainers;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework.Internal;
using static Hkn.FunctionalTests.Core.TestSetUp;

//namespace Hkn.Application.FunctionalTests.Modules.Notes;
namespace Hkn.FunctionalTests.Core;

[TestFixture]
public class CreerNoteCommandTest
{
    //private static ITestDatabase? _database;
    //private static CustomWebApplicationFactory _factory = null!;
    //private static IServiceScopeFactory _scopeFactory = null!;

    //[OneTimeSetUp]
    //public static async Task RunBeforeAnyTests()
    //{
    //    _database = await TestDatabaseFactory.CreateAsync();

    //    _factory = new CustomWebApplicationFactory(_database.GetConnection());

    //    _scopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
    //}

    [Test]
    public async Task Should_CreerNote()
    {
        CreerNoteCommand command = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.Interne,
            Commentaire = "Commentaire pour le test",
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes
        };
        Note note = await SendAsync(command);

    LienNote result = await SendAsync(new RecupererNoteParIdQuery() { Id = note.Id });

        _ = result.Should().NotBeNull();
        _ = result.Id.Should().Be(note.Id);
        _ = result.Note.Should().NotBeNull();
        _ = result.Note!.Statut.Should().Be(command.Statut);
        _ = result.Note.Visibilite.Should().Be(command.Visibilite);
        _ = result.Note.Criticite.Should().Be(command.Criticite);
        _ = result.Note.Commentaire.Should().Be(command.Commentaire);
        _ = result.CoucheMetier.Should().Be(command.CoucheMetier);
        _ = result.CoucheMetierId.Should().Be(command.CoucheMetierId);
        _ = result.Module.Should().Be(command.Module);
        _ = result.CreationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
        _ = result.ModificationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    }
}
