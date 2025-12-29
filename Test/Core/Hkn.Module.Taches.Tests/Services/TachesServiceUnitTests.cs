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
public class TachesServiceUnitTests
{
    private Mock<IHokenDbContext> _dbContextMock;
    private Mock<DbSet<TacheEntity>> _mockTachesSet;
    private Mock<IMapper> _mapperMock;
    private Mock<ILogger<TachesService>> _loggerMock;
    private TachesService _service;
    private List<TacheEntity> _tachesData;

    [SetUp]
    public void SetUp()
    {
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<TachesService>>();

        _tachesData = new List<TacheEntity>();
        _mockTachesSet = CreateMockDbSet(_tachesData);

        _dbContextMock.Setup(c => c.Taches).Returns(_mockTachesSet.Object);

        _service = new TachesService(_loggerMock.Object, _dbContextMock.Object, _mapperMock.Object);
    }

    private Mock<DbSet<TacheEntity>> CreateMockDbSet(List<TacheEntity> data)
    {
        var mockSet = new Mock<DbSet<TacheEntity>>();

        // On a juste besoin de simuler AddAsync (le service n'utilise pas le retour EntityEntry)
        mockSet
            .Setup(m => m.AddAsync(It.IsAny<TacheEntity>(), It.IsAny<CancellationToken>()))
            .Callback<TacheEntity, CancellationToken>((entity, _) => data.Add(entity))
            .Returns((TacheEntity _, CancellationToken __) =>
                new ValueTask<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TacheEntity>>(
                    (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<TacheEntity>)null!));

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
            Id = dto.ModuleId,
            ApplicationId = dto.Id,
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
        // Arrange
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "Old",
            Description = "OldDesc",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _tachesData.Add(entity);

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { entity.Id }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(entity);

        var dto = new Tache
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Titre = "New Title",
            Description = entity.Description,
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production
        };

        _mapperMock
            .Setup(m => m.Map(dto, entity))
            .Callback(() => entity.Titre = dto.Titre);

        _mapperMock
            .Setup(m => m.Map<Tache>(entity))
            .Returns(dto);

        // Act
        var result = await _service.UpdateTacheAsync(dto);

        // Assert
        result.Titre.Should().Be("New Title");
        entity.Titre.Should().Be("New Title");
    }

    [Test]
    public void UpdateTacheAsync_ShouldThrow_WhenTacheNotFound()
    {
        var dto = new Tache { ModuleId = Guid.NewGuid(), Titre = "titre" };

        _dbContextMock.Setup(c => c.Taches.FindAsync(new object[] { dto.ModuleId }, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((TacheEntity)null);

        Func<Task> act = async () => await _service.UpdateTacheAsync(dto);

        act.Should().ThrowAsync<ArgumentException>();
    }

    [Test]
    public async Task DeleteTacheAsync_ShouldCallFindAsync_WhenValid()
    {
        // Arrange
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "Titre",
            Description = "Desc",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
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

        // idem : le "soft delete" se fait via interceptor au SaveChanges, pas ici
    }

    [Test]
    public async Task RestoreTacheAsync_ShouldCallFindAsync_WhenValid()
    {
        // Arrange
        var entity = new TacheEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Titre = "Titre",
            Description = "Desc",
            Statut = Hkn.Domain.Modules.Taches.Enums.TacheStatutEnum.Brouillon,
            Criticite = Hkn.Domain.Modules.Taches.Enums.TacheCriticiteEnum.Normal,
            Type = Hkn.Domain.Modules.Taches.Enums.TacheTypeEnum.Etude,
            Categorie = Hkn.Domain.Modules.Taches.Enums.TacheCategorieEnum.Production,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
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
}
