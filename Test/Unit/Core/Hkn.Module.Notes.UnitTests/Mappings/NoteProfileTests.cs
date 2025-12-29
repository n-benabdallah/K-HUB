using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;
using Hkn.Module.Notes.Mappings;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Notes.UnitTests.Mappings;

[TestFixture]
public class NoteProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /*builder.AddConsole()*/);
        MapperConfiguration config = new(cfg =>
        {
            cfg.AddProfile<NoteProfile>(); // celui du module Notes
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void NoteEntity_Should_Map_To_Note()
    {
        // Arrange
        var entity = NoteEntityFactory.Create(commentaire: "test mapping");
        entity.ApplicationId = Guid.NewGuid();
        entity.Id = Guid.NewGuid();

        // Act
        var note = _mapper.Map<Note>(entity);

        // Assert
        note.Should().NotBeNull();
        note.Id.Should().Be(entity.ApplicationId);
        note.ModuleId.Should().Be(entity.Id);
        note.Commentaire.Should().Be(entity.Commentaire);
        note.Criticite.Should().Be((NoteCriticite)entity.Criticite);
        note.Statut.Should().Be((NoteStatut)entity.Statut);
        note.Visibilite.Should().Be((NoteVisibilite)entity.Visibilite);
        note.PublicationDate.Should().Be(entity.PublicationDate);
    }

    [Test]
    public void Note_Should_Map_To_NoteEntity()
    {
        // Arrange
        var note = new Note
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Commentaire = "abc",
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General
        };

        // Act
        var entity = _mapper.Map<NoteEntity>(note);

        // Assert
        entity.Should().NotBeNull();
        entity.ApplicationId.Should().Be(note.Id);
        entity.Id.Should().Be(note.ModuleId);
        entity.Commentaire.Should().Be(note.Commentaire);
        entity.Statut.Should().Be((NoteStatutEnum)note.Statut);
        entity.Criticite.Should().Be((NoteCriticiteEnum)note.Criticite);
        entity.Visibilite.Should().Be((NoteVisibiliteEnum)note.Visibilite);
        entity.PublicationDate.Should().Be(note.PublicationDate);
        entity.CreationDate.Should().Be(default);
        entity.ModificationDate.Should().Be(default);
        entity.SuppressionDate.Should().BeNull();
        entity.EstSupprime.Should().BeFalse();
    }

    [Test]
    public void Mapping_Should_Be_RoundTrip_Safe()
    {
        // Arrange
        var entity = NoteEntityFactory.Create(commentaire: "round trip test");

        // Act
        var dto = _mapper.Map<Note>(entity);
        var entity2 = _mapper.Map<NoteEntity>(dto);

        // Assert
        entity2.Should().NotBeNull();
        entity2.Id.Should().Be(entity.Id);
        entity2.ApplicationId.Should().Be(entity.ApplicationId);
        entity2.Commentaire.Should().Be(entity.Commentaire);
        entity2.Statut.Should().Be(entity.Statut);
        entity2.Criticite.Should().Be(entity.Criticite);
        entity2.Visibilite.Should().Be(entity.Visibilite);
    }
}
