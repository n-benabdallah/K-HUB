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
            _liensHangfireRelancesServiceMock.Object
        );
    }

    #region CreateRelanceAsync

    [Test]
    public async Task CreateRelanceAsync_Should_Throw_When_Relance_Is_Null()
    {
        // Act
        Func<Task> act = async () => await _service.CreateRelanceAsync(null!);

        // Assert – Exception générique avec message fonctionnel
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la création de la relance.");
    }

    [Test]
    public async Task CreateRelanceAsync_Should_Add_Relance_And_Schedule_Immediate_When_Frequence_UniqueImmediat()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var relanceInput = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.UniqueImmediat,
            DebutDate = DateTimeOffset.Now.AddDays(1)
        };

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Frequence = RelanceFrequenceEnum.UniqueImmediat,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relanceCree = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.UniqueImmediat
        };

        _mapperMock
            .Setup(m => m.Map<RelanceEntity>(relanceInput))
            .Returns(relanceEntity);

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(relanceCree);

        _hangfireServiceMock
            .Setup(h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()))
            .Returns("job-123");

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(It.IsAny<LienHangfireRelance>()))
            .Returns((LienHangfireRelance lien) => new LienHangfireRelanceEntity
            {
                ModuleId = lien.ModuleId,
                HangfireId = lien.HangfireId,
                DateExecution = lien.DateExecution
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelance>(It.IsAny<LienHangfireRelanceEntity>()))
            .Returns((LienHangfireRelanceEntity e) => new LienHangfireRelance
            {
                ModuleId = e.ModuleId,
                HangfireId = e.HangfireId,
                DateExecution = e.DateExecution
            });

        // Act
        var resultat = await _service.CreateRelanceAsync(relanceInput, CancellationToken.None);

        // Assert
        resultat.Should().Be(relanceCree);

        _relancesDbSetMock.Verify(
            s => s.AddAsync(relanceEntity, It.IsAny<CancellationToken>()),
            Times.Once);

        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Once);

        _liensHangfireRelancesDbSetMock.Verify(
            s => s.AddAsync(It.IsAny<LienHangfireRelanceEntity>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateRelanceAsync_Should_Schedule_At_DebutDate_When_Frequence_Not_UniqueImmediat()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var debut = DateTimeOffset.Now.AddDays(3);

        var relanceInput = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            DebutDate = debut
        };

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Frequence = RelanceFrequenceEnum.Mensuel,
            DebutDate = debut,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relanceCree = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            DebutDate = debut
        };

        _mapperMock.Setup(m => m.Map<RelanceEntity>(relanceInput)).Returns(relanceEntity);
        _mapperMock.Setup(m => m.Map<Relance>(relanceEntity)).Returns(relanceCree);

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(It.IsAny<LienHangfireRelance>()))
            .Returns(new LienHangfireRelanceEntity
            {
                ModuleId = moduleId,
                HangfireId = "job-123",
                DateExecution = debut
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelance>(It.IsAny<LienHangfireRelanceEntity>()))
            .Returns(new LienHangfireRelance
            {
                ModuleId = moduleId,
                HangfireId = "job-123",
                DateExecution = debut
            });

        DateTime? scheduledDate = null;

        _hangfireServiceMock
            .Setup(h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()))
            .Callback((Expression<Func<HangfireExecuteur, Task>> _, DateTime d) =>
            {
                scheduledDate = d;
            })
            .Returns("job-123");

        // Act
        var resultat = await _service.CreateRelanceAsync(relanceInput, CancellationToken.None);

        // Assert
        resultat.Should().Be(relanceCree);
        scheduledDate.Should().NotBeNull();

        // la méthode ScheduleRelanceAsync fait date.AddMinutes(1)
        scheduledDate!.Value.Should().BeCloseTo(
            relanceInput.DebutDate.AddMinutes(1).DateTime,
            precision: TimeSpan.FromMinutes(2));
    }

    #endregion

    #region UpdateRelanceAsync

    [Test]
    public async Task UpdateRelanceAsync_Should_Throw_When_Entity_Does_Not_Exist()
    {
        // Arrange
        var relance = new Relance { ModuleId = Guid.NewGuid() };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((RelanceEntity?)null);

        // Act
        Func<Task> act = async () => await _service.UpdateRelanceAsync(relance, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la mise à jour de la relance.");
    }

    [Test]
    public async Task UpdateRelanceAsync_Should_Remove_Hangfire_Job_When_Statut_Becomes_Annule_Or_Termine()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Statut = RelanceStatut.Annule
        };

        // IMPORTANT : bien mocker FindAsync (ValueTask + 2 params)
        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        _liensHangfireRelancesServiceMock
            .Setup(s => s.RecupererDernierHangfireIdAsync(moduleId))
            .Returns("job-123");

        _hangfireServiceMock
            .Setup(h => h.GetJobStateById("job-123"))
            .Returns("Deleted");

        _mapperMock
            .Setup(m => m.Map(relance, relanceEntity))
            .Returns(relanceEntity);

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(relance);

        // Act
        var resultat = await _service.UpdateRelanceAsync(relance, CancellationToken.None);

        // Assert
        resultat.Should().Be(relance);

        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob("job-123"), Times.Once);
        _hangfireServiceMock.Verify(h => h.GetJobStateById("job-123"), Times.Once);
    }

    [Test]
    public async Task UpdateRelanceAsync_Should_Throw_When_Entity_Is_SoftDeleted()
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

        var relance = new Relance
        {
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        // Act
        Func<Task> act = async () => await _service.UpdateRelanceAsync(relance, CancellationToken.None);

        // Assert : l’ArgumentException interne est enveloppée dans une Exception générique
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la mise à jour de la relance.");

        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task UpdateRelanceAsync_Should_Throw_When_Entity_Statut_Is_Termine()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            EstSupprime = false,
            Statut = RelanceStatutEnum.Termine,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        // Act
        Func<Task> act = async () => await _service.UpdateRelanceAsync(relance, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la mise à jour de la relance.");

        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob(It.IsAny<string>()), Times.Never);
    }
    #endregion

    #region DeleteRelanceAsync

    [Test]
    public async Task DeleteRelanceAsync_Should_Remove_Entity_And_Hangfire_Job()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            EstSupprime = false,
            Statut = RelanceStatutEnum.EnCours,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        _liensHangfireRelancesServiceMock
            .Setup(s => s.RecupererDernierHangfireIdAsync(moduleId))
            .Returns("job-123");

        _hangfireServiceMock
            .Setup(h => h.GetJobStateById("job-123"))
            .Returns("Deleted");

        var relanceRetour = new Relance
        {
            ModuleId = moduleId,
            Statut = RelanceStatut.EnCours
        };

        _mapperMock
            .Setup(m => m.Map<Relance>(relanceEntity))
            .Returns(relanceRetour);

        // Act
        var resultat = await _service.DeleteRelanceAsync(moduleId, CancellationToken.None);

        // Assert
        resultat.Should().Be(relanceRetour);

        _relancesDbSetMock.Verify(s => s.Remove(relanceEntity), Times.Once);
        _liensHangfireRelancesServiceMock.Verify(s => s.RecupererDernierHangfireIdAsync(moduleId), Times.Once);
        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob("job-123"), Times.Once);
        _hangfireServiceMock.Verify(h => h.GetJobStateById("job-123"), Times.Once);
    }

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

    #region FollowingSuccessfulExecutionAsync

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Terminate_Relance_When_UniqueImmediat()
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

        // 1) Bien mocker FindAsync : ValueTask + 2 paramètres
        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(relanceEntity));

        // 2) Map(relance, entity) (le retour est ignoré dans le service, donc on s'en fiche un peu)
        _mapperMock
            .Setup(m => m.Map(relance, relanceEntity))
            .Returns(relanceEntity);

        // 3) Map<Relance>(entity) → c'est CE résultat que le service retourne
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
        resultat.Should().NotBeNull();
        resultat.Statut.Should().Be(RelanceStatut.Termine);
        relance.Statut.Should().Be(RelanceStatut.Termine);

        // Pas de reprogrammation Hangfire pour UniqueImmediat
        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Never);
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
            FinDate = now.AddDays(-10), // Date de fin déjà passée
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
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
            .Returns(new Relance
            {
                ModuleId = moduleId,
                Frequence = RelanceFrequence.Mensuel,
                FinDate = relance.FinDate,
                Statut = RelanceStatut.Termine
            });

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.Termine);
        relance.Statut.Should().Be(RelanceStatut.Termine);

        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Never);
    }

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Set_Prevu_And_Reschedule_When_Recurrent_And_DebutDate_In_Future()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var finDate = now.AddYears(1);       // Très loin dans le futur
        var debutDate = now.AddMonths(6);    // Début dans le futur -> Prevu

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.Mensuel,
            DebutDate = debutDate,
            FinDate = finDate,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            DebutDate = debutDate,
            FinDate = finDate,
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
                DebutDate = debutDate,
                FinDate = finDate,
                Statut = RelanceStatut.Prevu
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(It.IsAny<LienHangfireRelance>()))
            .Returns((LienHangfireRelance lien) => new LienHangfireRelanceEntity
            {
                ModuleId = lien.ModuleId,
                HangfireId = lien.HangfireId,
                DateExecution = lien.DateExecution
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelance>(It.IsAny<LienHangfireRelanceEntity>()))
            .Returns((LienHangfireRelanceEntity e) => new LienHangfireRelance
            {
                ModuleId = e.ModuleId,
                HangfireId = e.HangfireId,
                DateExecution = e.DateExecution
            });

        _hangfireServiceMock
            .Setup(h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()))
            .Returns("job-456");

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.Prevu);
        relance.Statut.Should().Be(RelanceStatut.Prevu);

        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Once);

        _liensHangfireRelancesDbSetMock.Verify(
            s => s.AddAsync(It.IsAny<LienHangfireRelanceEntity>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Set_EnCours_And_Reschedule_When_Recurrent_And_DebutDate_Passed()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var finDate = now.AddYears(1);       // Très loin dans le futur
        var debutDate = now.AddDays(-10);    // Début dans le passé -> EnCours

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.Mensuel,
            DebutDate = debutDate,
            FinDate = finDate,
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Mensuel,
            DebutDate = debutDate,
            FinDate = finDate,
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
                DebutDate = debutDate,
                FinDate = finDate,
                Statut = RelanceStatut.EnCours
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(It.IsAny<LienHangfireRelance>()))
            .Returns((LienHangfireRelance lien) => new LienHangfireRelanceEntity
            {
                ModuleId = lien.ModuleId,
                HangfireId = lien.HangfireId,
                DateExecution = lien.DateExecution
            });

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelance>(It.IsAny<LienHangfireRelanceEntity>()))
            .Returns((LienHangfireRelanceEntity e) => new LienHangfireRelance
            {
                ModuleId = e.ModuleId,
                HangfireId = e.HangfireId,
                DateExecution = e.DateExecution
            });

        _hangfireServiceMock
            .Setup(h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()))
            .Returns("job-789");

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        resultat.Statut.Should().Be(RelanceStatut.EnCours);
        relance.Statut.Should().Be(RelanceStatut.EnCours);

        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Once);

        _liensHangfireRelancesDbSetMock.Verify(
            s => s.AddAsync(It.IsAny<LienHangfireRelanceEntity>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FollowingSuccessfulExecutionAsync_Should_Reschedule_Relance_When_Recurrent_And_Not_Finished()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var debut = DateTimeOffset.UtcNow.AddDays(-2);
        var fin = DateTimeOffset.UtcNow.AddDays(10);

        var relanceEntity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            Frequence = RelanceFrequenceEnum.Quotidien, // ⬅ ICI
            DebutDate = debut,
            FinDate = fin,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId,
            Frequence = RelanceFrequence.Quotidien, // ⬅ ET ICI
            Statut = RelanceStatut.EnCours,
            DebutDate = debut,
            FinDate = fin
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

        _hangfireServiceMock
            .Setup(h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()))
            .Returns("job-recurrent");

        // Act
        var resultat = await _service.FollowingSuccessfulExecutionAsync(relance, CancellationToken.None);

        // Assert
        relance.Statut.Should().BeOneOf(RelanceStatut.EnCours, RelanceStatut.Prevu);
        resultat.Statut.Should().Be(relance.Statut);

        _hangfireServiceMock.Verify(
            h => h.RegisterScheduledJob<HangfireExecuteur>(
                It.IsAny<Expression<Func<HangfireExecuteur, Task>>>(),
                It.IsAny<DateTime>()),
            Times.Once);
    }


    #endregion

    #region FollowingFailureExecutionAsync

    [Test]
    public async Task FollowingFailureExecutionAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var relance = new Relance
        {
            ModuleId = Guid.NewGuid()
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>()))
            .ReturnsAsync((RelanceEntity?)null);

        // Act
        Func<Task> act = async () => await _service.FollowingFailureExecutionAsync(relance, CancellationToken.None);

        // Assert – ici pas de try/catch dans le service, c’est bien une ArgumentException
        var ex = await act.Should().ThrowAsync<ArgumentException>();
        ex.Which.Message.Should().Be("Cette relance n'existe pas.");
    }

    [Test]
    public async Task FollowingFailureExecutionAsync_Should_Set_Statut_Echoue()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new RelanceEntity
        {
            Id = moduleId,
            Statut = RelanceStatutEnum.EnCours,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var relance = new Relance
        {
            ModuleId = moduleId
        };

        _relancesDbSetMock
            .Setup(s => s.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<RelanceEntity?>(entity));

        _mapperMock
            .Setup(m => m.Map<Relance>(entity))
            .Returns(new Relance { ModuleId = moduleId, Statut = RelanceStatut.Echoue });

        // Act
        var resultat = await _service.FollowingFailureExecutionAsync(relance, CancellationToken.None);

        // Assert
        entity.Statut.Should().Be(RelanceStatutEnum.Echoue);
        resultat.Statut.Should().Be(RelanceStatut.Echoue);
    }


    #endregion
}
