using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Infrastructure.SqlServer;
using Hkn.Module.Relances.Models;
using Hkn.Module.Relances.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Data.Sqlite;

namespace Hkn.Module.Relances.IntegrationTests.Services;

[TestFixture]
public class LiensHangfireRelancesServiceIntegrationTests
{
    private HokenDbContext _dbContext = null!;
    private IHokenDbContext _context = null!;
    private IMapper _mapper = null!;
    private ILogger<LiensHangfireRelancesService> _logger = null!;
    private LiensHangfireRelancesService _service = null!; 
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<HokenDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new HokenDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _context = _dbContext;

        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            // Mapping minimal pour ce service
            cfg.CreateMap<LienHangfireRelance, LienHangfireRelanceEntity>().ReverseMap();
        }, loggerFactory);

        _mapper = mapperConfig.CreateMapper();
        _logger = NullLogger<LiensHangfireRelancesService>.Instance;

        _service = new LiensHangfireRelancesService(_logger, _context, _mapper);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _dbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }

    #region Create + GetLienHangfireRelanceByIdsAsync

    [Test]
    public async Task CreateLien_Then_GetByIds_Should_Return_Same_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-123";

        var lien = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = DateTime.UtcNow
        };

        // Act
        var created = await _service.CreateLienHangfireRelanceAsync(lien, CancellationToken.None);
        await _dbContext.SaveChangesAsync();

        var fetched = await _service.GetLienHangfireRelanceByIdsAsync(hangfireId, moduleId, CancellationToken.None);

        // Assert
        fetched.Should().NotBeNull();
        fetched.ModuleId.Should().Be(moduleId);
        fetched.HangfireId.Should().Be(hangfireId);
        fetched.DateExecution.Should().BeCloseTo(lien.DateExecution, TimeSpan.FromSeconds(1));
    }

    [Test]
    public async Task GetLienHangfireRelanceByIdsAsync_Should_Throw_Generic_Exception_When_Not_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-not-found";

        // Act
        Func<Task> act = async () =>
            await _service.GetLienHangfireRelanceByIdsAsync(hangfireId, moduleId, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la récupération du lien entre hangfire et la relance.");
    }

    #endregion

    #region FilterLiensHangfireRelancesAsync

    [Test]
    public async Task FilterLiensHangfireRelancesAsync_Should_Filter_By_HangfireId_And_ModuleId()
    {
        // Arrange
        var moduleId1 = Guid.NewGuid();
        var moduleId2 = Guid.NewGuid();

        var liens = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow.AddHours(-2)
            },
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-002",
                DateExecution = DateTime.UtcNow.AddHours(-1)
            },
            new()
            {
                ModuleId = moduleId2,
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow
            }
        };

        await _dbContext.LiensHangfireRelances.AddRangeAsync(liens);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.FilterLiensHangfireRelancesAsync("job-001", moduleId1);

        // Assert
        result.Should().HaveCount(1);
        var lien = result.Single();
        lien.ModuleId.Should().Be(moduleId1);
        lien.HangfireId.Should().Be("job-001");
    }

    [Test]
    public async Task FilterLiensHangfireRelancesAsync_Should_Return_All_When_No_Filter()
    {
        // Arrange
        var liens = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = Guid.NewGuid(),
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow
            },
            new()
            {
                ModuleId = Guid.NewGuid(),
                HangfireId = "job-002",
                DateExecution = DateTime.UtcNow
            }
        };

        await _dbContext.LiensHangfireRelances.AddRangeAsync(liens);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.FilterLiensHangfireRelancesAsync(null, null);

        // Assert
        result.Should().HaveCount(2);
    }

    #endregion

    #region RecupererDernierHangfireIdAsync

    [Test]
    public async Task RecupererDernierHangfireIdAsync_Should_Return_Max_HangfireId_For_Module()
    {
        // Arrange
        var moduleId1 = Guid.NewGuid();
        var moduleId2 = Guid.NewGuid();

        var liens = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow.AddHours(-2)
            },
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-003",
                DateExecution = DateTime.UtcNow.AddHours(-1)
            },
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-002",
                DateExecution = DateTime.UtcNow
            },
            new()
            {
                ModuleId = moduleId2,
                HangfireId = "job-999",
                DateExecution = DateTime.UtcNow
            }
        };

        await _dbContext.LiensHangfireRelances.AddRangeAsync(liens);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = _service.RecupererDernierHangfireIdAsync(moduleId1);

        // Assert
        result.Should().Be("job-003");
    }

    [Test]
    public async Task RecupererDernierHangfireIdAsync_Should_Return_Null_When_No_Lien_For_Module()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var liens = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = Guid.NewGuid(),
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow
            }
        };

        await _dbContext.LiensHangfireRelances.AddRangeAsync(liens);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = _service.RecupererDernierHangfireIdAsync(moduleId);

        // Assert
        result.Should().BeNull();
    }

    #endregion


}
