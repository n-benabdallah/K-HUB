using FluentAssertions;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Hkn.Domain.Common.Interfaces;

namespace Hkn.Application.Tests.Modules.Notes.Models;

[TestFixture]
public class LienNoteEntityTests
{
    [Test]
    public void New_LienNoteEntity_Should_Have_Expected_Defaults()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var userId = Guid.NewGuid();

        var lien = new LienNoteEntity
        {
            CreationDate = now,
            ModificationDate = now,
            CreationUserId = userId,
            ModificationUserId = userId,
            EstSupprime = false
        };

        // Assert – identifiants / couplage
        lien.Id.Should().Be(Guid.Empty);
        lien.ModuleId.Should().Be(Guid.Empty);
        lien.CoucheMetierId.Should().Be(Guid.Empty);

        // Enums sans initialiseur mais avec valeurs par défaut implicites (premiers éléments)
        lien.Module.Should().Be(LienNoteModuleEnum.ModuleNotes);
        lien.CoucheMetier.Should().Be(LienNoteCoucheMetierEnum.Dossier);

        // Audit entité
        lien.CreationDate.Should().Be(now);
        lien.ModificationDate.Should().Be(now);
        lien.EstSupprime.Should().BeFalse();
        lien.SuppressionDate.Should().BeNull();
        lien.SuppressionToken.Should().BeNull();

        // Audit utilisateur
        lien.CreationUserId.Should().Be(userId);
        lien.ModificationUserId.Should().Be(userId);
        lien.SuppressionUserId.Should().BeNull();
    }

    [Test]
    public void LienNoteEntity_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var id = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var coucheMetierId = Guid.NewGuid();
        var created = DateTimeOffset.UtcNow.AddDays(-3);
        var modified = DateTimeOffset.UtcNow.AddDays(-1);
        var suppressionDate = DateTimeOffset.UtcNow;
        var suppressionToken = Guid.NewGuid();
        var creationUserId = Guid.NewGuid();
        var modificationUserId = Guid.NewGuid();
        var suppressionUserId = Guid.NewGuid();

        var lien = new LienNoteEntity
        {
            Id = id,
            ModuleId = moduleId,
            Module = LienNoteModuleEnum.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetierEnum.Sinistre,
            CoucheMetierId = coucheMetierId,
            CreationDate = created,
            ModificationDate = modified,
            EstSupprime = true,
            SuppressionDate = suppressionDate,
            SuppressionToken = suppressionToken,
            CreationUserId = creationUserId,
            ModificationUserId = modificationUserId,
            SuppressionUserId = suppressionUserId
        };

        // Assert
        lien.Id.Should().Be(id);
        lien.ModuleId.Should().Be(moduleId);
        lien.Module.Should().Be(LienNoteModuleEnum.ModuleNotes);
        lien.CoucheMetier.Should().Be(LienNoteCoucheMetierEnum.Sinistre);
        lien.CoucheMetierId.Should().Be(coucheMetierId);

        lien.CreationDate.Should().Be(created);
        lien.ModificationDate.Should().Be(modified);
        lien.EstSupprime.Should().BeTrue();
        lien.SuppressionDate.Should().Be(suppressionDate);
        lien.SuppressionToken.Should().Be(suppressionToken);

        lien.CreationUserId.Should().Be(creationUserId);
        lien.ModificationUserId.Should().Be(modificationUserId);
        lien.SuppressionUserId.Should().Be(suppressionUserId);
    }

    [Test]
    public void LienNoteEntity_Should_Implement_Audit_Interfaces()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var userId = Guid.NewGuid();

        IAuditableEntity auditableEntity = new LienNoteEntity
        {
            CreationDate = now,
            ModificationDate = now,
            CreationUserId = userId,
            ModificationUserId = userId,
            EstSupprime = false
        };

        IAuditableUserEntity auditableUserEntity = (IAuditableUserEntity)auditableEntity;

        // Assert audit entité
        auditableEntity.EstSupprime.Should().BeFalse();
        auditableEntity.SuppressionDate.Should().BeNull();
        auditableEntity.SuppressionToken.Should().BeNull();

        // Assert audit utilisateur
        auditableUserEntity.CreationUserId.Should().Be(userId);
        auditableUserEntity.ModificationUserId.Should().Be(userId);
        auditableUserEntity.SuppressionUserId.Should().BeNull();
    }

    [Test]
    public void SoftDelete_Pattern_Should_Be_Consistent_For_LienNote()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var token = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var lien = new LienNoteEntity
        {
            CreationDate = now.AddDays(-2),
            ModificationDate = now,
            CreationUserId = userId,
            ModificationUserId = userId,
            EstSupprime = false
        };

        // Act
        lien.EstSupprime = true;
        lien.SuppressionDate = now;
        lien.SuppressionToken = token;
        lien.SuppressionUserId = userId;

        // Assert
        lien.EstSupprime.Should().BeTrue();
        lien.SuppressionDate.Should().Be(now);
        lien.SuppressionToken.Should().Be(token);
        lien.SuppressionUserId.Should().Be(userId);
    }
}
