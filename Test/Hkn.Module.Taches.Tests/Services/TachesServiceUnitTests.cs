using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Module.Taches.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Taches.Tests.Services;

[TestFixture]
public class TachesServiceTests
{
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<ILogger<TachesService>> _loggerMock = null!;
    private TachesService _service = null!;
    private Mock<DbSet<TacheEntity>> _mockTachesSet = null!;
    private List<TacheEntity> _tachesData = null!;

    [SetUp]
    public void Setup()
    {
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<TachesService>>();

        _tachesData = new List<TacheEntity>();
        _mockTachesSet = CreateMockDbSet(_tachesData);

        _dbContextMock.Setup(c => c.Taches).Returns(_mockTachesSet.Object);

        _service = new TachesService(
            _loggerMock.Object,
            _dbContextMock.Object,
            _mapperMock.Object);
    }

    private Mock<DbSet<TacheEntity>> CreateMockDbSet(List<TacheEntity> data)
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<TacheEntity>>();

        mockSet.As<IQueryable<TacheEntity>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<TacheEntity>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<TacheEntity>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<TacheEntity>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

        mockSet.Setup(m => m.AddAsync(It.IsAny<TacheEntity>(), It.IsAny<CancellationToken>()))
               .Callback<TacheEntity, CancellationToken>((entity, _) => data.Add(entity))
               .ReturnsAsync((TacheEntity entity, CancellationToken _) => null!);

        return mockSet;
    }

    [Test]
    public async Task CreateTacheAsync_ShouldMapAndAddEntity()
    {
        // Arrange
        var dto = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = "Test tâche",
            Description = "Desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        var entity = new TacheEntity
        {
            ApplicationId = dto.Id,
            Id = dto.ModuleId,
            Titre = dto.Titre,
            Description = dto.Description,
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _mapperMock.Setup(m => m.Map<TacheEntity>(dto)).Returns(entity);
        _mapperMock.Setup(m => m.Map<Tache>(entity)).Returns(dto);

        // Act
        var result = await _service.CreateTacheAsync(dto);

        // Assert
        _dbContextMock.Verify(
            c => c.Taches.AddAsync(entity, It.IsAny<CancellationToken>()),
            Times.Once);

        result.Should().Be(dto);
        _tachesData.Should().Contain(entity);
    }

    [Test]
    public async Task UpdateTacheAsync_ShouldModifyTitre_WhenValid()
    {
        // Arrange : une entité existante en base
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "Ancien titre",
            Description = "Desc",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-3),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = false
        };

        _tachesData.Add(entity);

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        var dto = new Tache
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Titre = "Nouveau titre",
            Description = entity.Description,
            Statut = TacheStatut.Publie,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        // Map(dto, entity) met à jour l'entité
        _mapperMock
            .Setup(m => m.Map(dto, entity))
            .Callback(() =>
            {
                entity.Titre = dto.Titre;
                entity.Statut = (Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum)dto.Statut;
            });

        // Le service retourne _mapper.Map<Tache>(tache) (dto)
        _mapperMock
            .Setup(m => m.Map<Tache>(dto))
            .Returns(dto);

        // Act
        var result = await _service.UpdateTacheAsync(dto);

        // Assert
        result.Titre.Should().Be("Nouveau titre");
        entity.Titre.Should().Be("Nouveau titre");
    }

    [Test]
    public void UpdateTacheAsync_ShouldThrow_WhenTacheNotFound()
    {
        // Arrange
        var dto = new Tache
        {
            ModuleId = Guid.NewGuid(),
            Titre = "Titre",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { dto.ModuleId }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((TacheEntity?)null);

        // Act
        Func<Task> act = async () => await _service.UpdateTacheAsync(dto);

        // Assert
        act.Should().ThrowAsync<ArgumentException>()
           .WithMessage("Cette tache n'existe pas.");
    }

    [Test]
    public async Task DeleteTacheAsync_ShouldCallFindAsync_WhenValid()
    {
        // Arrange
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "A supprimer",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-3),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = false
        };

        _tachesData.Add(entity);

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        // Act
        await _service.DeleteTacheAsync(entity.Id);

        // Assert
        _dbContextMock.Verify(
            c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()),
            Times.Once);

        // Comme pour les notes : on ne teste pas ici la soft-delete gérée par l'interceptor SaveChangesAsync
    }

    [Test]
    public async Task RestoreTacheAsync_ShouldCallFindAsync_WhenValid()
    {
        // Arrange
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "Tâche supprimée",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-3),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            EstSupprime = true,
            SuppressionDate = DateTimeOffset.UtcNow.AddDays(-1)
        };

        _tachesData.Add(entity);

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        // Act
        await _service.RestoreTacheAsync(entity.Id);

        // Assert
        _dbContextMock.Verify(
            c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    //// Éventuellement, comme pour les notes, tu peux ajouter plus tard :
    //// [Test]
    //// public async Task FilterTachesAsync_ShouldReturnMatchingTaches_WhenTitreMatches()
    //// [Test]
    //// public async Task ListTachesByApplicationIdsAsync_ShouldReturnTaches_WhenIdsMatch()
    //// en miroir des tests commentés dans NotesServiceTests.
}
