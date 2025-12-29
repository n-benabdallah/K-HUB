using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Infrastructure.Hangfire;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Hkn.Module.Relances.Interfaces;
using Hkn.Module.Relances.Models;
using Hkn.Module.Relances.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace Hkn.Module.Relances.Tests.Services;

[TestFixture]
public class RelancesServiceUnitTests
{
    private Mock<ILogger<RelancesService>> _loggerMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IHangfireService> _hangfireServiceMock = null!;
    private Mock<ILiensHangfireRelancesService> _liensHangfireRelancesServiceMock = null!;

    private Mock<DbSet<RelanceEntity>> _relancesDbSetMock = null!;
    private Mock<DbSet<LienHangfireRelanceEntity>> _liensHangfireRelancesDbSetMock = null!;

    private RelancesService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _loggerMock = new Mock<ILogger<RelancesService>>();
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _hangfireServiceMock = new Mock<IHangfireService>();
        _liensHangfireRelancesServiceMock = new Mock<ILiensHangfireRelancesService>();

        _relancesDbSetMock = new Mock<DbSet<RelanceEntity>>();
        _liensHangfireRelancesDbSetMock = new Mock<DbSet<LienHangfireRelanceEntity>>();

        _dbContextMock.Setup(c => c.Relances).Returns(_relancesDbSetMock.Object);
        _dbContextMock.Setup(c => c.LiensHangfireRelances).Returns(_liensHangfireRelancesDbSetMock.Object);

        _service = new RelancesService(
            _loggerMock.Object,
            _dbContextMock.Object,
            _mapperMock.Object,
            _hangfireServiceMock.Object,
            _liensHangfireRelancesServiceMock.Object);
    }

    #region FilterRelancesAsync

    [Test]
    public async Task FilterRelancesAsync_Should_Return_Filtered_Relances()
    {
        // Arrange
        var filtre = new RelanceFiltre
        {
            Statut = RelanceStatut.EnCours,
            Supprime = false
        };

        var entities = new List<RelanceEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationId = Guid.NewGuid(),
                Statut = RelanceStatutEnum.EnCours,
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationId = Guid.NewGuid(),
                Statut = RelanceStatutEnum.Termine,
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow
            }
        }.AsQueryable();

        var relancesSetMock = new Mock<DbSet<RelanceEntity>>();

        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Provider).Returns(entities.Provider);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Expression).Returns(entities.Expression);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.ElementType).Returns(entities.ElementType);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.GetEnumerator()).Returns(() => entities.GetEnumerator());

        _dbContextMock.Setup(c => c.Relances).Returns(relancesSetMock.Object);

        _mapperMock.Setup(m => m.Map<List<Relance>>(It.IsAny<List<RelanceEntity>>()))
            .Returns(new List<Relance> { new() { ModuleId = entities.First().Id } });

        // Act
        var result = await _service.FilterRelancesAsync(filtre, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
    }

    #endregion

    #region ListRelancesIdAsync

    [Test]
    public async Task ListRelancesIdAsync_Should_Return_Relances_For_Given_ApplicationIds()
    {
        // Arrange
        var appId1 = Guid.NewGuid();
        var appId2 = Guid.NewGuid();

        var data = new List<RelanceEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationId = appId1,
                Statut = RelanceStatutEnum.EnCours,
                EstSupprime = false
            },
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationId = appId2,
                Statut = RelanceStatutEnum.EnCours,
                EstSupprime = false
            }
        }.AsQueryable();

        var relancesSetMock = new Mock<DbSet<RelanceEntity>>();
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Provider).Returns(data.Provider);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Expression).Returns(data.Expression);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.ElementType).Returns(data.ElementType);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());

        _dbContextMock.Setup(c => c.Relances).Returns(relancesSetMock.Object);

        // Act
        var result = await _service.ListRelancesIdAsync(new[] { appId1 }, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(data.First().Id);
    }

    #endregion

    #region CreateRelanceAsync

    [Test]
    public async Task CreateRelanceAsync_Should_Map_Add_And_Return_Created_Relance()
    {
        // Arrange
        var relance = new Relance
        {
            ModuleId = Guid.NewGuid(),
            Frequence = RelanceFrequence.UniqueImmediat,
            Statut = RelanceStatut.EnCours
        };

        var entity = new RelanceEntity
        {
            Id = relance.ModuleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.UniqueImmediat,
            EstSupprime = false
        };

        _mapperMock
            .Setup(m => m.Map<RelanceEntity>(relance))
            .Returns(entity);

        _mapperMock
            .Setup(m => m.Map<Relance>(entity))
            .Returns(relance);

        _relancesDbSetMock
            .Setup(s => s.AddAsync(entity, It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<RelanceEntity>>(
                (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<RelanceEntity>)null!));

        // Act
        var result = await _service.CreateRelanceAsync(relance, CancellationToken.None);

        // Assert
        result.Should().Be(relance);
        _relancesDbSetMock.Verify(s => s.AddAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task CreateRelanceAsync_Should_Throw_Generic_Exception_When_Mapper_Fails()
    {
        // Arrange
        var relance = new Relance
        {
            ModuleId = Guid.NewGuid(),
            Frequence = RelanceFrequence.UniqueImmediat,
            Statut = RelanceStatut.EnCours
        };

        _mapperMock
            .Setup(m => m.Map<RelanceEntity>(relance))
            .Throws(new InvalidOperationException("Mapping error"));

        // Act
        Func<Task> act = async () => await _service.CreateRelanceAsync(relance, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la création de la relance.");
        ex.Which.InnerException.Should().BeOfType<InvalidOperationException>();
    }

    #endregion

    #region UpdateRelanceAsync

    [Test]
    public async Task UpdateRelanceAsync_Should_Update_Existing_Relance()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            EstSupprime = false
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(entity));

        var dto = new Relance
        {
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours,
            Frequence = RelanceFrequence.UniqueImmediat
        };

        _mapperMock
            .Setup(m => m.Map(dto, entity))
            .Returns(entity);

        _mapperMock
            .Setup(m => m.Map<Relance>(entity))
            .Returns(dto);

        // Act
        var result = await _service.UpdateRelanceAsync(dto, CancellationToken.None);

        // Assert
        result.ModuleId.Should().Be(moduleId);
        _mapperMock.Verify(m => m.Map(dto, entity), Times.Once);
    }

    [Test]
    public async Task UpdateRelanceAsync_Should_Throw_Generic_Exception_When_NotFound()
    {
        // Arrange
        var dto = new Relance { ModuleId = Guid.NewGuid() };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>((RelanceEntity?)null));

        // Act
        Func<Task> act = async () => await _service.UpdateRelanceAsync(dto, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la mise à jour de la relance.");
    }

    #endregion

    #region GetRelanceByIdAsync

    [Test]
    public async Task GetRelanceByIdAsync_Should_Return_Relance_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            EstSupprime = false
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(entity));

        _mapperMock
            .Setup(m => m.Map<Relance>(entity))
            .Returns(new Relance { ModuleId = moduleId });

        // Act
        var result = await _service.GetRelanceByIdAsync(moduleId, CancellationToken.None);

        // Assert
        result.ModuleId.Should().Be(moduleId);
    }

    [Test]
    public async Task GetRelanceByIdAsync_Should_Throw_Generic_Exception_When_NotFound()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>((RelanceEntity?)null));

        // Act
        Func<Task> act = async () => await _service.GetRelanceByIdAsync(moduleId, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la récupération de la relance.");
    }

    #endregion

    #region FollowingSuccessfulExecutionAsync

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Terminate_Unique_Relance()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.UniqueImmediat,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.UniqueImmediat,
            Statut = RelanceStatut.EnCours
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        _mapperMock
            .Setup(m => m.Map(relance, relanceEntity))
            .Returns(relanceEntity);

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(new Relance
            {
                ModuleId = moduleId,
                Frequence = RelanceFrequence.UniqueImmediat,
                Statut = RelanceStatut.Termine
            });

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.Termine);
    }

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Reprogram_Recurrent_Relance_When_Next_Occurence_Exists()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.Mensuel,
            DebutDate = now.AddDays(-30),
            FinDate = now.AddDays(30),
            ProchaineExecutionDate = now,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            DebutDate = relanceEntity.DebutDate,
            FinDate = relanceEntity.FinDate,
            Statut = RelanceStatut.EnCours
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        _mapperMock
            .Setup(m => m.Map(relance, relanceEntity))
            .Returns(relanceEntity);

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(relance);

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.EnCours);
    }

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Terminate_Recurrent_Relance_When_No_Next_Occurence_Before_FinDate()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.Mensuel,
            FinDate = now.AddDays(-10),
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            Statut = RelanceStatut.EnCours
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        _mapperMock
            .Setup(m => m.Map(relance, relanceEntity))
            .Returns(relanceEntity);

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(new Relance
            {
                ModuleId = moduleId,
                Frequence = RelanceFrequence.Mensuel,
                Statut = RelanceStatut.Termine
            });

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.Termine);
    }

    #endregion

    #region DeleteRelanceAsync

    [Test]
    public async Task DeleteRelanceAsync_Should_Throw_When_Entity_Already_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            EstSupprime = true,
            Statut = RelanceStatutEnum.EnCours,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        // Act
        Func<Task> act = async () => await _service.DeleteRelanceAsync(moduleId, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la suppression de la relance.");

        _relancesDbSetMock.Verify(s => s.Remove(It.IsAny<RelanceEntity>()), Times.Never);
        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region GetRelanceByApplicationIdAsync

    [Test]
    public async Task GetRelanceByApplicationIdAsync_Should_Return_Relance_When_Found()
    {
        // Arrange
        var appId = Guid.NewGuid();

        var data = new List<RelanceEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationId = appId,
                Statut = RelanceStatutEnum.EnCours,
                EstSupprime = false
            }
        }.AsQueryable();

        var relancesSetMock = new Mock<DbSet<RelanceEntity>>();
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Provider).Returns(data.Provider);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.Expression).Returns(data.Expression);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.ElementType).Returns(data.ElementType);
        relancesSetMock.As<IQueryable<RelanceEntity>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());

        _dbContextMock.Setup(c => c.Relances).Returns(relancesSetMock.Object);

        _mapperMock.Setup(m => m.Map<Relance>(It.IsAny<RelanceEntity>()))
            .Returns(new Relance { ModuleId = data.First().Id });

        // Act
        var result = await _service.GetRelanceByApplicationIdAsync(appId, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
    }

    #endregion
}
