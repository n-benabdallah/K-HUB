using FluentAssertions;
using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;

namespace Hkn.Domain.Tests.Modules.Taches;

[TestFixture]
public class TacheEntityTests
{
    [Test]
    public void New_TacheEntity_Should_Have_Expected_Defaults()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var tache = new TacheEntity
        {
            Titre = "Tâche de test",
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Assert – identifiants
        tache.Id.Should().Be(Guid.Empty);
        tache.ApplicationId.Should().Be(Guid.Empty);

        // Propriétés liées à l’affectation
        tache.PersonneAffecteeId.Should().BeNull();

        // Propriétés métier
        tache.Titre.Should().Be("Tâche de test");
        tache.Description.Should().BeNull();

        // Enums (valeurs par défaut de la classe / enums)
        tache.Statut.Should().Be(TacheStatutEnum.Brouillon);
        tache.Criticite.Should().Be(TacheCriticiteEnum.Normal);
        tache.Type.Should().Be(TacheTypeEnum.Etude);              // premier élément de l’énum
        tache.Categorie.Should().Be(TacheCategorieEnum.Production); // premier élément de l’énum

        // Dates métier
        tache.PublicationDate.Should().BeNull();
        tache.AffectationDate.Should().BeNull();
        tache.DebutTraitementDate.Should().BeNull();
        tache.FinTraitementDate.Should().BeNull();

        // Soft delete / audit
        tache.EstSupprime.Should().BeFalse();
        tache.SuppressionDate.Should().BeNull();
        tache.SuppressionToken.Should().BeNull();

        // Audit dates sont celles qu'on a passées
        tache.CreationDate.Should().Be(now);
        tache.ModificationDate.Should().Be(now);
    }

    [Test]
    public void TacheEntity_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var id = Guid.NewGuid();
        var appId = Guid.NewGuid();
        var personneAffecteeId = Guid.NewGuid();

        var created = DateTimeOffset.UtcNow.AddDays(-3);
        var modified = DateTimeOffset.UtcNow.AddDays(-1);
        var publication = DateTimeOffset.UtcNow.AddDays(-2);
        var affectation = DateTimeOffset.UtcNow.AddDays(-2);
        var debutTraitement = DateTimeOffset.UtcNow.AddDays(-1);
        var finTraitement = DateTimeOffset.UtcNow;

        var suppression = DateTimeOffset.UtcNow;
        var suppressionToken = Guid.NewGuid();

        var tache = new TacheEntity
        {
            Id = id,
            ApplicationId = appId,
            PersonneAffecteeId = personneAffecteeId,
            Titre = "Traitement dossier X",
            Description = "Description de la tâche",
            Statut = TacheStatutEnum.EnCours,
            Criticite = TacheCriticiteEnum.Critique,
            Type = TacheTypeEnum.Relance,
            Categorie = TacheCategorieEnum.Gestion,
            PublicationDate = publication,
            AffectationDate = affectation,
            DebutTraitementDate = debutTraitement,
            FinTraitementDate = finTraitement,
            CreationDate = created,
            ModificationDate = modified,
            EstSupprime = true,
            SuppressionDate = suppression,
            SuppressionToken = suppressionToken
        };

        // Assert
        tache.Id.Should().Be(id);
        tache.ApplicationId.Should().Be(appId);
        tache.PersonneAffecteeId.Should().Be(personneAffecteeId);
        tache.Titre.Should().Be("Traitement dossier X");
        tache.Description.Should().Be("Description de la tâche");

        tache.Statut.Should().Be(TacheStatutEnum.EnCours);
        tache.Criticite.Should().Be(TacheCriticiteEnum.Critique);
        tache.Type.Should().Be(TacheTypeEnum.Relance);
        tache.Categorie.Should().Be(TacheCategorieEnum.Gestion);

        tache.PublicationDate.Should().Be(publication);
        tache.AffectationDate.Should().Be(affectation);
        tache.DebutTraitementDate.Should().Be(debutTraitement);
        tache.FinTraitementDate.Should().Be(finTraitement);

        tache.CreationDate.Should().Be(created);
        tache.ModificationDate.Should().Be(modified);
        tache.EstSupprime.Should().BeTrue();
        tache.SuppressionDate.Should().Be(suppression);
        tache.SuppressionToken.Should().Be(suppressionToken);
    }

    [Test]
    public void TacheEntity_Should_Implement_IAuditableEntity_Contract()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        IAuditableEntity auditable = new TacheEntity
        {
            Titre = "Audit test",
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Assert – on vérifie juste que les propriétés du contrat existent et sont utilisables
        auditable.EstSupprime.Should().BeFalse();
        auditable.SuppressionDate.Should().BeNull();
        auditable.SuppressionToken.Should().BeNull();

        auditable.CreationDate.Should().Be(now);
        auditable.ModificationDate.Should().Be(now);
    }

    [Test]
    public void SoftDelete_Pattern_Should_Be_Consistent()
    {
        // Arrange0
        var now = DateTimeOffset.UtcNow;
        var token = Guid.NewGuid();

        var tache = new TacheEntity
        {
            Titre = "Soft delete test",
            CreationDate = now.AddDays(-1),
            ModificationDate = now,
            EstSupprime = false
        };

        // Act
        tache.EstSupprime = true;
        tache.SuppressionDate = now;
        tache.SuppressionToken = token;

        // Assert
        tache.EstSupprime.Should().BeTrue();
        tache.SuppressionDate.Should().Be(now);
        tache.SuppressionToken.Should().Be(token);
    }
}
