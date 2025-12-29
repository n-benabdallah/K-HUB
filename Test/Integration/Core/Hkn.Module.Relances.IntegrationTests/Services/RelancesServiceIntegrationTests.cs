// RelancesServiceIntegrationTests.cs
using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Hkn.Infrastructure.SqlServer;
using Hkn.Infrastructure.SqlServer.Interceptors;
using Hkn.Module.Relances.Interfaces;
using Hkn.Module.Relances.Mappings;
using Hkn.Module.Relances.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Relances.IntegrationTests.Services;

[TestFixture]
public class RelancesServiceIntegrationTests
{
    private HokenDbContext _dbContext = null!;
    private IMapper _mapper = null!;
    private Mock<IHangfireService> _hangfireServiceMock = null!;
    private Mock<ILiensHangfireRelancesService> _liensHangfireRelancesServiceMock = null!;
    private Mock<ILogger<RelancesService>> _loggerMock = null!;
    private RelancesService _service = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var interceptor = new AuditableInterceptor();
        var options = new DbContextOptionsBuilder<HokenDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(interceptor)
            .Options;

        _dbContext = new HokenDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        var loggerFactory = LoggerFactory.Create(builder => { });

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RelanceProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();

        _hangfireServiceMock = new Mock<IHangfireService>();
        _liensHangfireRelancesServiceMock = new Mock<ILiensHangfireRelancesService>();
        _loggerMock = new Mock<ILogger<RelancesService>>();

        _service = new RelancesService(
            _loggerMock.Object,
            _dbContext,
            _mapper,
            _hangfireServiceMock.Object,
            _liensHangfireRelancesServiceMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    [Test]
    public async Task FilterRelancesAsync_Should_Filter_By_Supprime_Statut_And_CreationDate()
    {
        // Arrange
        var creationDate = DateTimeOffset.UtcNow.Date;

        var r1 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow.AddDays(-1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10),
            CreationDate = creationDate,
            ModificationDate = creationDate,
            EstSupprime = false
        };

        var r2 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow.AddDays(-1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10),
            CreationDate = creationDate,
            ModificationDate = creationDate,
            EstSupprime = true
        };

        var r3 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Statut = RelanceStatutEnum.Annule,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow.AddDays(-1),
            FinDate = DateTimeOffset.UtcNow.AddDays(10),
            CreationDate = creationDate.AddDays(1),
            ModificationDate = creationDate.AddDays(1),
            EstSupprime = false
        };

        _dbContext.Relances.AddRange(r1, r2, r3);
        await _dbContext.SaveChangesAsync();

        var filtre = new RelanceFiltre
        {
            InclureSupprime = false,
            Statut = RelanceStatut.EnCours,
            CreationDate = creationDate
        };

        // Act
        var result = await _service.FilterRelancesAsync(filtre, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        var relance = result.Single();
        relance.Id.Should().Be(r1.ApplicationId);
        relance.ModuleId.Should().Be(r1.Id);
    }

    [Test]
    public async Task ListRelancesIdAsync_Should_Return_ApplicationIds_For_Given_Ids()
    {
        // Arrange
        var appId1 = Guid.NewGuid();
        var appId2 = Guid.NewGuid();
        var appId3 = Guid.NewGuid();

        var r1 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = appId1,
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddDays(1),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var r2 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = appId2,
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddDays(1),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var r3 = new RelanceEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = appId3,
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddDays(1),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _dbContext.Relances.AddRange(r1, r2, r3);
        await _dbContext.SaveChangesAsync();

        var ids = new[] { appId1, appId3 };

        // Act
        var result = await _service.ListRelancesIdAsync(ids, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Select(r => r.Id).Should().BeEquivalentTo(new[] { appId1, appId3 });
    }

    [Test]
    public async Task DeleteRelanceAsync_Should_SoftDelete_Relance_And_Remove_Hangfire_Job_After_SaveChanges()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new RelanceEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddDays(1),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _dbContext.Relances.Add(entity);
        await _dbContext.SaveChangesAsync();

        _liensHangfireRelancesServiceMock
            .Setup(s => s.RecupererDernierHangfireIdAsync(moduleId))
            .Returns("job-123");

        _hangfireServiceMock
            .Setup(h => h.GetJobStateById("job-123"))
            .Returns("Deleted");

        // Act
        var result = await _service.DeleteRelanceAsync(moduleId, CancellationToken.None);
        await _dbContext.SaveChangesAsync(); // déclenche l'interceptor => soft-delete

        // Assert
        result.ModuleId.Should().Be(moduleId);

        var inDb = await _dbContext.Relances.FindAsync(moduleId);
        inDb.Should().NotBeNull();
        inDb!.EstSupprime.Should().BeTrue();
        inDb.SuppressionDate.Should().NotBeNull();

        _hangfireServiceMock.Verify(h => h.RemoveScheduledJob("job-123"), Times.Once);
        _hangfireServiceMock.Verify(h => h.GetJobStateById("job-123"), Times.Once);
    }

    [Test]
    public async Task DeleteRelanceAsync_Should_Throw_Generic_Exception_When_Already_SoftDeleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new RelanceEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Statut = RelanceStatutEnum.EnCours,
            Type = RelanceTypeEnum.DemandeRIB,
            Frequence = RelanceFrequenceEnum.Mensuel,
            Methode = RelanceMethodeEnum.Mail,
            DebutDate = DateTimeOffset.UtcNow,
            FinDate = DateTimeOffset.UtcNow.AddDays(1),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = true
        };

        _dbContext.Relances.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        Func<Task> act = async () => await _service.DeleteRelanceAsync(moduleId, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la suppression de la relance.");
    }
}
