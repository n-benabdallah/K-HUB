using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Mappings;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Application.LienTaches.Enums;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.UnitTests.Modules.Taches.Mappings;

[TestFixture]
public class LienTacheProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);

        var config = new MapperConfiguration(cfg =>
        {
            // IMPORTANT :
            // LienTacheProfile contient la map CreerTacheCommand -> LienTache
            // et mappe LienTache.Tache à partir de CreerTacheCommand.
            // Pour que ça fonctionne, AutoMapper doit aussi connaître
            // la map CreerTacheCommand -> Tache définie dans TacheProfile.
            cfg.AddProfile<LienTacheProfile>();
            cfg.AddProfile<TacheProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void LienTacheEntity_Should_Map_To_LienTache()
    {
        // Arrange
        var entity = new LienTacheEntity
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienTacheModuleEnum.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetierEnum.Dossier,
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
        var dto = _mapper.Map<LienTache>(entity);

        // Assert – champs "structurels"
        dto.Id.Should().Be(entity.Id);
        dto.ModuleId.Should().Be(entity.ModuleId);
        dto.Module.Should().Be((LienTacheModule)entity.Module);
        dto.CoucheMetier.Should().Be((LienTacheCoucheMetier)entity.CoucheMetier);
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

        // Le profil ignore Tache dans ce mapping
        dto.Tache.Should().BeNull();
        // Le profil ignore LiensNotes : on ne teste pas sa valeur car
        // elle dépend éventuellement du constructeur du modèle (null ou collection vide)
    }

    [Test]
    public void LienTache_Should_Map_To_LienTacheEntity()
    {
        // Arrange
        var dto = new LienTache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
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
        var entity = _mapper.Map<LienTacheEntity>(dto);

        // Assert – Id ignoré (géré par la couche infra / EF)
        entity.Id.Should().Be(Guid.Empty);

        // Champs "structurels"
        entity.ModuleId.Should().Be(dto.ModuleId);
        entity.Module.Should().Be((LienTacheModuleEnum)dto.Module);
        entity.CoucheMetier.Should().Be((LienTacheCoucheMetierEnum)dto.CoucheMetier);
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
    public void CreerTacheCommand_Should_Map_To_LienTache()
    {
        // Arrange
        var cmd = new CreerTacheCommand
        {
            Titre = "Tâche test",
            Description = "Desc test",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PersonneAffecteeId = Guid.NewGuid(),
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreateurID = Guid.NewGuid()
        };

        // Act
        var lien = _mapper.Map<LienTache>(cmd);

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

        // Et surtout : Tache est mappée via TacheProfile (CreerTacheCommand -> Tache)
        lien.Tache.Should().NotBeNull();
        lien.Tache!.Titre.Should().Be(cmd.Titre);
        lien.Tache.Description.Should().Be(cmd.Description);
        lien.Tache.Statut.Should().Be(cmd.Statut);
        lien.Tache.Criticite.Should().Be(cmd.Criticite);
        lien.Tache.Type.Should().Be(cmd.Type);
        lien.Tache.Categorie.Should().Be(cmd.Categorie);
        lien.Tache.PersonneAffecteeId.Should().Be(cmd.PersonneAffecteeId);

        // Champs ignorés dans TacheProfile doivent rester à leur valeur par défaut
        lien.Tache.Id.Should().Be(Guid.Empty);
        lien.Tache.ModuleId.Should().Be(Guid.Empty);
        lien.Tache.PublicationDate.Should().BeNull();
        lien.Tache.AffectationDate.Should().BeNull();
        lien.Tache.DebutTraitementDate.Should().BeNull();
        lien.Tache.FinTraitementDate.Should().BeNull();
    }
}
