using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Hkn.Infrastructure.SqlServer;
using Hkn.Infrastructure.SqlServer.Interceptors;
using Hkn.Module.Taches.Mappings;
using Hkn.Module.Taches.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Taches.IntegrationTests.Services;

[TestFixture]
public class TachesServiceIntegrationTests
{
    private HokenDbContext _dbContext = null!;
    private TachesService _service = null!;
    private IMapper _mapper = null!; 
    private SqliteConnection _connection = null!;

    [SetUp]
    public void Setup()
    {
        var interceptor = new AuditableInterceptor();

        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var auditableInterceptor = new AuditableInterceptor();

        var options = new DbContextOptionsBuilder<HokenDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(auditableInterceptor)
            .Options;

        _dbContext = new HokenDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");


        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(TacheProfile).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        _service = new TachesService(
            Mock.Of<ILogger<TachesService>>(),
            _dbContext,
            _mapper);
    }

    [TearDown]
    public async Task Cleanup()
    {
        await _dbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Test]
    public async Task CreateTacheAsync_ShouldSetCreationAndModificationDates()
    {
        // Arrange
        var tache = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = "Test tâche",
            Description = "Desc test",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        // Act
        var result = await _service.CreateTacheAsync(tache);
        await _dbContext.SaveChangesAsync();

        // Assert
        var entity = await _dbContext.Taches.FindAsync(tache.ModuleId);
        entity.Should().NotBeNull();
        entity!.CreationDate.Should().NotBe(default);
        entity.ModificationDate.Should().NotBe(default);
    }

    [Test]
    public async Task UpdateTacheAsync_ShouldUpdateModificationDate_And_Titre()
    {
        // Arrange : on insère une entité existante
        var entity = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Titre initial",
            Description = "Desc initiale",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            PublicationDate = null,
            AffectationDate = null,
            DebutTraitementDate = null,
            FinTraitementDate = null,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-3),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-3),
            EstSupprime = false
        };

        _dbContext.Taches.Add(entity);
        await _dbContext.SaveChangesAsync();

        var dto = new Tache
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Titre = "Titre mis à jour",
            Description = entity.Description,
            Statut = TacheStatut.Publie,        // pour tester la logique de PublicationDate
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        // Act
        var result = await _service.UpdateTacheAsync(dto);
        await _dbContext.SaveChangesAsync();

        // Assert
        var updated = await _dbContext.Taches.FindAsync(entity.Id);
        updated.Should().NotBeNull();
        updated!.Titre.Should().Be("Titre mis à jour");
        updated.ModificationDate.Should().BeAfter(entity.CreationDate);
    }

    [Test]
    public async Task FilterTachesAsync_ShouldReturnMatchingTaches_WhenTitreMatches()
    {
        // Arrange
        var t1 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "abc - tâche",
            Description = "desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = false
        };

        var t2 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "xyz - autre",
            Description = "desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = false
        };

        _dbContext.Taches.AddRange(t1, t2);
        await _dbContext.SaveChangesAsync();

        var filtre = new TacheFiltre
        {
            Titre = "abc"
        };

        // Act
        var result = await _service.FilterTachesAsync(filtre);

        // Assert
        result.Should().HaveCount(1);
        result[0].Titre.Should().Contain("abc");
    }

    [Test]
    public async Task FilterTachesAsync_ShouldApplyStatutFilter()
    {
        // Arrange
        var t1 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "Brouillon",
            Description = "desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var t2 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "Publiée",
            Description = "desc",
            Statut = TacheStatutEnum.Publie,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _dbContext.Taches.AddRange(t1, t2);
        await _dbContext.SaveChangesAsync();

        var filtre = new TacheFiltre
        {
            Statut = TacheStatut.Brouillon
        };

        // Act
        var result = await _service.FilterTachesAsync(filtre);

        // Assert
        result.Should().HaveCount(1);
        result[0].Statut.Should().Be(TacheStatut.Brouillon);
    }

    [Test]
    public async Task ListTachesByApplicationIdsAsync_ShouldReturnTaches_WhenIdsMatch()
    {
        // Arrange
        var t1 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "T1",
            Description = "desc t1",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var t2 = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "T2",
            Description = "desc t2",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _dbContext.Taches.AddRange(t1, t2);
        await _dbContext.SaveChangesAsync();

        var ids = new[] { t1.ApplicationId, t2.ApplicationId };

        // Act
        var result = await _service.ListTachesByApplicationIdsAsync(ids);

        // Assert
        result.Should().HaveCount(2);
    }

    [Test]
    public async Task DeleteTacheAsync_ShouldSetEstSupprime_WhenInterceptorRuns()
    {
        // Arrange
        var t = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "À supprimer",
            Description = "Desc à supprimer",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = false
        };

        _dbContext.Taches.Add(t);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.DeleteTacheAsync(t.Id);
        await _dbContext.SaveChangesAsync(); // déclenche l'interceptor

        // Assert
        var updated = await _dbContext.Taches.FindAsync(t.Id);
        updated.Should().NotBeNull();
        updated!.EstSupprime.Should().BeTrue();
        updated.SuppressionDate.Should().NotBeNull();
    }

    [Test]
    public async Task RestoreTacheAsync_ShouldClearEstSupprime_WhenInterceptorRuns()
    {
        // Arrange
        var t = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            Titre = "Supprimée",
            Description = "Desc à restaurer",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = true,
            SuppressionDate = DateTimeOffset.UtcNow.AddDays(-1)
        };

        _dbContext.Taches.Add(t);
        await _dbContext.SaveChangesAsync();

        // Act
        await _service.RestoreTacheAsync(t.Id);
        await _dbContext.SaveChangesAsync();

        // Assert
        var updated = await _dbContext.Taches.FindAsync(t.Id);
        updated.Should().NotBeNull();
        updated!.EstSupprime.Should().BeFalse();
        updated.SuppressionDate.Should().BeNull();
    }

    [Test]
    public async Task UpdateTacheAsync_ShouldSetPublicationDate_When_ChangingFromBrouillonToEnCours_And_NoExistingPublicationDate()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var entity = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Tâche de test",
            Description = "Desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            PublicationDate = null,
            AffectationDate = null,
            DebutTraitementDate = null,
            FinTraitementDate = null,
            CreationDate = now.AddDays(-1),
            ModificationDate = now.AddDays(-1),
            EstSupprime = false
        };

        _dbContext.Taches.Add(entity);
        await _dbContext.SaveChangesAsync();

        var dto = new Tache
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            PersonneAffecteeId = null,
            Titre = entity.Titre,
            Description = entity.Description,
            Statut = TacheStatut.EnCours,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PublicationDate = null,
            AffectationDate = null,
            DebutTraitementDate = null,
            FinTraitementDate = null
        };

        // Act
        var result = await _service.UpdateTacheAsync(dto);
        await _dbContext.SaveChangesAsync();

        var updated = await _dbContext.Taches.FindAsync(entity.Id);

        // Assert
        result.PublicationDate.Should().NotBeNull("le service doit positionner la date de publication si la tâche n'est plus en brouillon");
        updated!.PublicationDate.Should().NotBeNull("l'entité EF doit refléter la date de publication définie par le service");

        // Optionnel : vérifier que la date est "récente"
        updated.PublicationDate!.Value.Should().BeAfter(now.AddMinutes(-1));
    }

    [Test]
    public async Task FilterTachesAsync_ShouldExcludeSoftDeleted_ByDefault()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var active = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Active",
            Description = "Active desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            EstSupprime = false,
            CreationDate = now.AddDays(-2),
            ModificationDate = now.AddDays(-1)
        };

        var deleted = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Supprimée",
            Description = "Deleted desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            EstSupprime = true,
            SuppressionDate = now.AddDays(-1),
            CreationDate = now.AddDays(-3),
            ModificationDate = now.AddDays(-2)
        };

        _dbContext.Taches.AddRange(active, deleted);
        await _dbContext.SaveChangesAsync();

        var filtre = new TacheFiltre
        {
            // InclureSupprime = null par défaut → on doit exclure les supprimées
        };

        // Act
        var result = await _service.FilterTachesAsync(filtre);

        // Assert
        result.Should().HaveCount(1);
        result[0].ModuleId.Should().Be(active.Id);
    }

    [Test]
    public async Task FilterTachesAsync_ShouldIncludeSoftDeleted_WhenInclureSupprimeTrue()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var active = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Active",
            Description = "Active desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            EstSupprime = false,
            CreationDate = now.AddDays(-2),
            ModificationDate = now.AddDays(-1)
        };

        var deleted = new TacheEntity
        {
            ApplicationId = Guid.NewGuid(),
            Id = Guid.NewGuid(),
            PersonneAffecteeId = null,
            Titre = "Supprimée",
            Description = "Deleted desc",
            Statut = TacheStatutEnum.Brouillon,
            Criticite = TacheCriticiteEnum.Normal,
            Type = TacheTypeEnum.Etude,
            Categorie = TacheCategorieEnum.Production,
            EstSupprime = true,
            SuppressionDate = now.AddDays(-1),
            CreationDate = now.AddDays(-3),
            ModificationDate = now.AddDays(-2)
        };

        _dbContext.Taches.AddRange(active, deleted);
        await _dbContext.SaveChangesAsync();

        var filtre = new TacheFiltre
        {
            InclureSupprime = true
        };

        // Act
        var result = await _service.FilterTachesAsync(filtre);

        // Assert
        result.Should().HaveCount(2);
        result.Select(t => t.ModuleId).Should().BeEquivalentTo(new[] { active.Id, deleted.Id });
    }
}
