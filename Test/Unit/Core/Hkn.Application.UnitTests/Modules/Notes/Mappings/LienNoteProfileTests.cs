using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Mappings;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.UnitTests.Modules.Notes.Mappings;

[TestFixture]
public class LienNoteProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);

        var config = new MapperConfiguration(cfg =>
        {
            // IMPORTANT :
            // LienNoteProfile contient la map CreerNoteCommand -> LienNote
            // et mappe LienNote.Note à partir de CreerNoteCommand.
            // Pour que ça fonctionne, AutoMapper doit aussi connaître
            // la map CreerNoteCommand -> Note définie dans NoteProfile.
            cfg.AddProfile<LienNoteProfile>();
            cfg.AddProfile<NoteProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void LienNoteEntity_Should_Map_To_LienNote()
    {
        // Arrange
        var entity = new LienNoteEntity
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienNoteModuleEnum.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            SuppressionDate = null,
            EstSupprime = false,
            SuppressionToken = Guid.NewGuid(),
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            SuppressionUserId = Guid.NewGuid()
        };

        // Act
        var dto = _mapper.Map<LienNote>(entity);

        // Assert – champs "structurels"
        dto.Id.Should().Be(entity.Id);
        dto.ModuleId.Should().Be(entity.ModuleId);
        dto.Module.Should().Be((LienNoteModule)entity.Module);
        dto.CoucheMetier.Should().Be((LienNoteCoucheMetier)entity.CoucheMetier);
        dto.CoucheMetierId.Should().Be(entity.CoucheMetierId);

        // Audit / utilisateur
        dto.CreationDate.Should().Be(entity.CreationDate);
        dto.ModificationDate.Should().Be(entity.ModificationDate);
        dto.SuppressionDate.Should().Be(entity.SuppressionDate);
        dto.EstSupprime.Should().Be(entity.EstSupprime);
        dto.SuppressionToken.Should().Be(entity.SuppressionToken);
        dto.CreationUserId.Should().Be(entity.CreationUserId);
        dto.ModificationUserId.Should().Be(entity.ModificationUserId);
        dto.SuppressionUserId.Should().Be(entity.SuppressionUserId);

        // Le profil ignore Note dans ce mapping
        dto.Note.Should().BeNull();
    }

    [Test]
    public void LienNote_Should_Map_To_LienNoteEntity()
    {
        // Arrange
        var dto = new LienNote
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            EstSupprime = true,
            SuppressionToken = Guid.NewGuid(),
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            SuppressionUserId = Guid.NewGuid(),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            SuppressionDate = DateTimeOffset.UtcNow
        };

        // Act
        var entity = _mapper.Map<LienNoteEntity>(dto);

        // Assert – Id ignoré (géré par infra / EF)
        entity.Id.Should().Be(Guid.Empty);

        // Champs "structurels"
        entity.ModuleId.Should().Be(dto.ModuleId);
        entity.Module.Should().Be((LienNoteModuleEnum)dto.Module);
        entity.CoucheMetier.Should().Be((LienNoteCoucheMetierEnum)dto.CoucheMetier);
        entity.CoucheMetierId.Should().Be(dto.CoucheMetierId);

        // Audit / utilisateur ignorés par le mapping :
        // ils doivent rester à leur valeur par défaut
        entity.CreationDate.Should().Be(default);
        entity.ModificationDate.Should().Be(default);
        entity.SuppressionDate.Should().BeNull();
        entity.EstSupprime.Should().BeFalse();
        entity.SuppressionToken.Should().BeNull();
        entity.CreationUserId.Should().Be(Guid.Empty);
        entity.ModificationUserId.Should().Be(Guid.Empty);
        entity.SuppressionUserId.Should().BeNull();
    }

    [Test]
    public void CreerNoteCommand_Should_Map_To_LienNote()
    {
        // Arrange
        var cmd = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "comm",
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        // Act
        var lien = _mapper.Map<LienNote>(cmd);

        // Assert – champs de liaison
        lien.Module.Should().Be(cmd.Module);
        lien.CoucheMetier.Should().Be(cmd.CoucheMetier);
        lien.CoucheMetierId.Should().Be(cmd.CoucheMetierId);

        // Champs ignorés explicitement dans le Profile
        lien.Id.Should().Be(Guid.Empty);
        lien.ModuleId.Should().Be(Guid.Empty);
        lien.CreationDate.Should().Be(default);
        lien.ModificationDate.Should().Be(default);
        lien.SuppressionDate.Should().BeNull();
        lien.EstSupprime.Should().BeFalse();
        lien.SuppressionToken.Should().BeNull();
        lien.CreationUserId.Should().Be(Guid.Empty);
        lien.ModificationUserId.Should().Be(Guid.Empty);
        lien.SuppressionUserId.Should().BeNull();

        // Et surtout : Note est mappée via NoteProfile (CreerNoteCommand -> Note)
        lien.Note.Should().NotBeNull();
        lien.Note!.Commentaire.Should().Be(cmd.Commentaire);
        lien.Note.Statut.Should().Be(cmd.Statut);
        lien.Note.Criticite.Should().Be(cmd.Criticite);
        lien.Note.Visibilite.Should().Be(cmd.Visibilite);
    }
}
