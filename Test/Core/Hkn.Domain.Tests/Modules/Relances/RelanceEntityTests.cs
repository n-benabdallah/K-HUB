using FluentAssertions;
using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Tests.Modules.Relances;

[TestFixture]
public class RelanceEntityTests
{
    [Test]
    public void New_RelanceEntity_Should_Have_Expected_Defaults()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var relance = new RelanceEntity
        {
            // IAuditableEntity impose ces champs
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Assert – identifiants
        relance.Id.Should().Be(Guid.Empty);
        relance.ApplicationId.Should().Be(Guid.Empty);

        // Enums (valeurs par défaut de la classe / enums)
        relance.Statut.Should().Be(RelanceStatutEnum.Cree);
        relance.Type.Should().Be(RelanceTypeEnum.Personnalisee);        // premier élément de l’énum
        relance.Frequence.Should().Be(RelanceFrequenceEnum.Quotidien);  // premier élément de l’énum
        relance.Methode.Should().Be(RelanceMethodeEnum.Courrier);       // premier élément de l’énum

        // Dates métier
        relance.DebutDate.Should().Be(default(DateTimeOffset));
        relance.FinDate.Should().Be(default(DateTimeOffset));

        // Soft delete / audit
        relance.EstSupprime.Should().BeFalse();
        relance.SuppressionDate.Should().BeNull();
        relance.SuppressionToken.Should().BeNull();

        // Audit dates sont celles qu'on a passées
        relance.CreationDate.Should().Be(now);
        relance.ModificationDate.Should().Be(now);
    }

    [Test]
    public void RelanceEntity_All_Properties_Should_Be_Settable()
    {
        // Arrange
        var id = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var created = DateTimeOffset.UtcNow.AddDays(-5);
        var modified = DateTimeOffset.UtcNow.AddDays(-1);
        var debut = DateTimeOffset.UtcNow.AddDays(1);
        var fin = DateTimeOffset.UtcNow.AddDays(10);

        var suppression = DateTimeOffset.UtcNow;
        var suppressionToken = Guid.NewGuid();

        var relance = new RelanceEntity
        {
            Id = id,
            ApplicationId = appId,
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.Paiement,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = debut,
            FinDate = fin,
            CreationDate = created,
            ModificationDate = modified,
            EstSupprime = true,
            SuppressionDate = suppression,
            SuppressionToken = suppressionToken
        };

        // Assert – identifiants
        relance.Id.Should().Be(id);
        relance.ApplicationId.Should().Be(appId);

        // Enums
        relance.Statut.Should().Be(RelanceStatutEnum.EnCours);
        relance.Type.Should().Be(RelanceTypeEnum.Paiement);
        relance.Frequence.Should().Be(RelanceFrequenceEnum.Mensuel);
        relance.Methode.Should().Be(RelanceMethodeEnum.Mail);

        // Dates métier
        relance.DebutDate.Should().Be(debut);
        relance.FinDate.Should().Be(fin);

        // Soft delete / audit
        relance.EstSupprime.Should().BeTrue();
        relance.SuppressionDate.Should().Be(suppression);
        relance.SuppressionToken.Should().Be(suppressionToken);

        // Audit
        relance.CreationDate.Should().Be(created);
        relance.ModificationDate.Should().Be(modified);
    }

    [Test]
    public void RelanceEntity_Should_Implement_IAuditableEntity_Contract()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        IAuditableEntity auditable = new RelanceEntity
        {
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
}
