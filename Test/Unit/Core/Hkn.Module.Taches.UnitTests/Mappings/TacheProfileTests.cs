using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Hkn.Module.Taches.Mappings;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Taches.UnitTests.Mappings;

[TestFixture]
public class TacheProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TacheProfile>(); // profile du module Taches
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void TacheEntity_Should_Map_To_Tache()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var entity = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = Guid.NewGuid(),
            Titre = "Titre tâche",
            Description = "Desc tâche",
            Statut = TacheStatutEnum.EnCours,
            Criticite = TacheCriticiteEnum.Critique,
            Type = TacheTypeEnum.Relance,
            Categorie = TacheCategorieEnum.Gestion,
            PublicationDate = now.AddDays(-5),
            AffectationDate = now.AddDays(-4),
            DebutTraitementDate = now.AddDays(-3),
            FinTraitementDate = now.AddDays(-1),

            // audit (pas utilisés dans le mapping, mais peu importe ici)
            CreationDate = now.AddDays(-10),
            ModificationDate = now.AddDays(-2),
            EstSupprime = false
        };

        // Act
        var tache = _mapper.Map<Tache>(entity);

        // Assert
        tache.Should().NotBeNull();

        // Ids inversés Application <-> Module
        tache.Id.Should().Be(entity.ApplicationId);
        tache.ModuleId.Should().Be(entity.Id);

        // Champs simples
        tache.PersonneAffecteeId.Should().Be(entity.PersonneAffecteeId);
        tache.Titre.Should().Be(entity.Titre);
        tache.Description.Should().Be(entity.Description);

        // Enums
        tache.Statut.Should().Be((TacheStatut)entity.Statut);
        tache.Criticite.Should().Be((TacheCriticite)entity.Criticite);
        tache.Type.Should().Be((TacheType)entity.Type);
        tache.Categorie.Should().Be((TacheCategorie)entity.Categorie);

        // Dates métier
        tache.PublicationDate.Should().Be(entity.PublicationDate);
        tache.AffectationDate.Should().Be(entity.AffectationDate);
        tache.DebutTraitementDate.Should().Be(entity.DebutTraitementDate);
        tache.FinTraitementDate.Should().Be(entity.FinTraitementDate);
    }

    [Test]
    public void Tache_Should_Map_To_TacheEntity()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var dto = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            PersonneAffecteeId = Guid.NewGuid(),
            Titre = "Titre DTO",
            Description = "Desc DTO",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PublicationDate = now.AddDays(-2),
            AffectationDate = now.AddDays(-1),
            DebutTraitementDate = now,
            FinTraitementDate = now.AddDays(1)
        };

        // Act
        var entity = _mapper.Map<TacheEntity>(dto);

        // Assert
        entity.Should().NotBeNull();

        // Ids inversés
        entity.ApplicationId.Should().Be(dto.Id);
        entity.Id.Should().Be(dto.ModuleId);

        // Champs simples
        entity.PersonneAffecteeId.Should().Be(dto.PersonneAffecteeId);
        entity.Titre.Should().Be(dto.Titre);
        entity.Description.Should().Be(dto.Description);

        // Enums
        entity.Statut.Should().Be((TacheStatutEnum)dto.Statut);
        entity.Criticite.Should().Be((TacheCriticiteEnum)dto.Criticite);
        entity.Type.Should().Be((TacheTypeEnum)dto.Type);
        entity.Categorie.Should().Be((TacheCategorieEnum)dto.Categorie);

        // Dates métier
        entity.PublicationDate.Should().Be(dto.PublicationDate);
        entity.AffectationDate.Should().Be(dto.AffectationDate);
        entity.DebutTraitementDate.Should().Be(dto.DebutTraitementDate);
        entity.FinTraitementDate.Should().Be(dto.FinTraitementDate);

        // Champs audit ignorés dans le profile → valeurs par défaut
        entity.CreationDate.Should().Be(default);
        entity.ModificationDate.Should().Be(default);
        entity.SuppressionDate.Should().BeNull();
        entity.EstSupprime.Should().BeFalse();
        entity.SuppressionToken.Should().BeNull();
    }

    [Test]
    public void Mapping_Should_Be_RoundTrip_Safe()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var entity = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = Guid.NewGuid(),
            Titre = "Round trip",
            Description = "RT desc",
            Statut = TacheStatutEnum.EnCours,
            Criticite = TacheCriticiteEnum.Important,
            Type = TacheTypeEnum.MiseEnDemeure,
            Categorie = TacheCategorieEnum.Sinistre,
            PublicationDate = now.AddDays(-3),
            AffectationDate = now.AddDays(-2),
            DebutTraitementDate = now.AddDays(-1),
            FinTraitementDate = now,
            CreationDate = now.AddDays(-3),
            ModificationDate = now.AddDays(-3),
            EstSupprime = false
        };

        // Act
        var dto = _mapper.Map<Tache>(entity);
        var entity2 = _mapper.Map<TacheEntity>(dto);

        // Assert – on vérifie la cohérence sur les champs “métier”
        entity2.Id.Should().Be(entity.Id);
        entity2.ApplicationId.Should().Be(entity.ApplicationId);
        entity2.PersonneAffecteeId.Should().Be(entity.PersonneAffecteeId);
        entity2.Titre.Should().Be(entity.Titre);
        entity2.Description.Should().Be(entity.Description);
        entity2.Statut.Should().Be(entity.Statut);
        entity2.Criticite.Should().Be(entity.Criticite);
        entity2.Type.Should().Be(entity.Type);
        entity2.Categorie.Should().Be(entity.Categorie);
        entity2.PublicationDate.Should().Be(entity.PublicationDate);
        entity2.AffectationDate.Should().Be(entity.AffectationDate);
        entity2.DebutTraitementDate.Should().Be(entity.DebutTraitementDate);
        entity2.FinTraitementDate.Should().Be(entity.FinTraitementDate);
    }
}