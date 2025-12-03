using FluentAssertions;
using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;

namespace Hkn.Domain.Tests.Modules.Notes;

[TestFixture]
public class NoteEntityTests
{
    [Test]
    public void New_NoteEntity_Should_Have_Expected_Defaults()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var note = new NoteEntity
        {
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Assert – identifiants
        note.Id.Should().Be(Guid.Empty);
        note.ApplicationId.Should().Be(Guid.Empty);

        // Enums (valeurs par défaut de la classe)
        note.Statut.Should().Be(NoteStatutEnum.Brouillon);
        note.Criticite.Should().Be(NoteCriticiteEnum.Normal);
        note.Visibilite.Should().Be(NoteVisibiliteEnum.General);

        // Champs optionnels
        note.Commentaire.Should().BeNull();
        note.PublicationDate.Should().BeNull();

        // Soft delete / audit
        note.EstSupprime.Should().BeFalse();
        note.SuppressionDate.Should().BeNull();
        note.SuppressionToken.Should().BeNull();

        // Audit dates sont celles qu'on a passées
        note.CreationDate.Should().Be(now);
        note.ModificationDate.Should().Be(now);
    }

    [Test]
    public void NoteEntity_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var id = Guid.NewGuid();
        var appId = Guid.NewGuid();
        var created = DateTimeOffset.UtcNow.AddDays(-2);
        var modified = DateTimeOffset.UtcNow.AddDays(-1);
        var publication = DateTimeOffset.UtcNow;
        var suppression = DateTimeOffset.UtcNow;
        var suppressionToken = Guid.NewGuid();

        var note = new NoteEntity
        {
            Id = id,
            ApplicationId = appId,
            Statut = NoteStatutEnum.Publie,
            Criticite = NoteCriticiteEnum.Critique,
            Visibilite = NoteVisibiliteEnum.General,
            Commentaire = "note de test",
            PublicationDate = publication,
            CreationDate = created,
            ModificationDate = modified,
            EstSupprime = true,
            SuppressionDate = suppression,
            SuppressionToken = suppressionToken
        };

        // Assert
        note.Id.Should().Be(id);
        note.ApplicationId.Should().Be(appId);
        note.Statut.Should().Be(NoteStatutEnum.Publie);
        note.Criticite.Should().Be(NoteCriticiteEnum.Critique);
        note.Visibilite.Should().Be(NoteVisibiliteEnum.General);
        note.Commentaire.Should().Be("note de test");
        note.PublicationDate.Should().Be(publication);
        note.CreationDate.Should().Be(created);
        note.ModificationDate.Should().Be(modified);
        note.EstSupprime.Should().BeTrue();
        note.SuppressionDate.Should().Be(suppression);
        note.SuppressionToken.Should().Be(suppressionToken);
    }

    [Test]
    public void NoteEntity_Should_Implement_IAuditableEntity_Contract()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        IAuditableEntity auditable = new NoteEntity
        {
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Assert – on vérifie juste que les propriétés du contrat existent et sont utilisables
        auditable.EstSupprime.Should().BeFalse();
        auditable.SuppressionDate.Should().BeNull();
        auditable.SuppressionToken.Should().BeNull();
    }

    [Test]
    public void SoftDelete_Pattern_Should_Be_Consistent()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var token = Guid.NewGuid();

        var note = new NoteEntity
        {
            CreationDate = now.AddDays(-1),
            ModificationDate = now,
            EstSupprime = false
        };

        // Act
        note.EstSupprime = true;
        note.SuppressionDate = now;
        note.SuppressionToken = token;

        // Assert
        note.EstSupprime.Should().BeTrue();
        note.SuppressionDate.Should().Be(now);
        note.SuppressionToken.Should().Be(token);
    }
}
