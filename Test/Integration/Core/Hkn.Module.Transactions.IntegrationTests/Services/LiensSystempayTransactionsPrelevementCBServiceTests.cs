using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Models;
using Hkn.Module.Transactions.Services;
using Hkn.Module.Transactions.IntegrationTests.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Transactions.IntegrationTests.Services;

[TestFixture]
public class LiensSystempayTransactionsPrelevementCBServiceTests
{
    private IMapper _mapper = null!;
    private LiensSystempayTransactionsPrelevementCBService _service = null!;
    private LiensSystempayTransactionsPrelevementCBTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<ILogger<LiensSystempayTransactionsPrelevementCBService>> _loggerMock = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LiensSystempayTransactionsPrelevementCBTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new LiensSystempayTransactionsPrelevementCBTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.LiensSystempayTransactionsPrelevementCB)
            .Returns(_dbContext.LiensSystempayTransactionsPrelevementCB);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

        // AutoMapper : on charge le TransactionProfile du module
        var moduleAssembly = Assembly.Load("Hkn.Module.Transactions");

        var mapperConfig = new MapperConfiguration(
            cfg =>
            {
                var profileType = moduleAssembly.GetType(
                    "Hkn.Module.Transactions.Mappings.TransactionProfile",
                    throwOnError: true);

                var profileInstance = (Profile)Activator.CreateInstance(profileType!)!;
                cfg.AddProfile(profileInstance);
            },
            NullLoggerFactory.Instance
        );

        _mapper = mapperConfig.CreateMapper();

        _loggerMock = new Mock<ILogger<LiensSystempayTransactionsPrelevementCBService>>();

        _service = new LiensSystempayTransactionsPrelevementCBService(
            _loggerMock.Object,
            _contextMock.Object,
            _mapper);
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext?.Dispose();
        _connection?.Dispose();
    }

    #region CreateLienSystempayTransactionAsync

    [Test]
    public async Task CreateLienSystempayTransactionAsync_Should_Add_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var lien = new LienSystempayTransactionPrelevementCB
        {
            ModuleId = moduleId,
            SystempayId = "SYS-123",
            UrlTransaction = "https://systempay.test/payment/123"
        };

        // Act
        var result = await _service.CreateLienSystempayTransactionAsync(lien, CancellationToken.None);

        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.SystempayId, Is.EqualTo("SYS-123"));

        var entityInDb = await _dbContext.LiensSystempayTransactionsPrelevementCB.SingleAsync();
        Assert.That(entityInDb.ModuleId, Is.EqualTo(moduleId));
        Assert.That(entityInDb.SystempayId, Is.EqualTo("SYS-123"));
        Assert.That(entityInDb.UrlTransaction, Is.EqualTo("https://systempay.test/payment/123"));
    }


    #endregion

    #region GetLienByTransactionIdAsync

    [Test]
    public void GetLienByTransactionIdAsync_Should_Throw_When_Lien_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetLienByTransactionIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lien n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du lien par son Id de Transaction."));
    }

    [Test]
    public async Task GetLienByTransactionIdAsync_Should_Return_Lien_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new LienSystempayTransactionPrelevementCBEntity
        {
            ModuleId = moduleId,
            SystempayId = "SYS-999",
            UrlTransaction = "https://systempay.test/payment/123"
        };

        _dbContext.LiensSystempayTransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetLienByTransactionIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.SystempayId, Is.EqualTo("SYS-999"));
    }

    #endregion

    #region GetLienBySystempayIdAsync

    [Test]
    public void GetLienBySystempayIdAsync_Should_Throw_When_Lien_Not_Found()
    {
        // Arrange
        var systempayId = "UNKNOWN-ID";

        // Act
        var act = () => _service.GetLienBySystempayIdAsync(systempayId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lien n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du lien par son Id de Systempay."));
    }

    [Test]
    public async Task GetLienBySystempayIdAsync_Should_Return_Lien_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var systempayId = "SYS-ABC";

        var entity = new LienSystempayTransactionPrelevementCBEntity
        {
            ModuleId = moduleId,
            SystempayId = systempayId,
            UrlTransaction = "https://systempay.test/payment/123"
        };

        _dbContext.LiensSystempayTransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetLienBySystempayIdAsync(systempayId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.SystempayId, Is.EqualTo(systempayId));
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour les liens Systempay / TransactionsPrelevementCB.
/// </summary>
internal class LiensSystempayTransactionsPrelevementCBTestDbContext : SqliteTestDbContextBase
{
    public LiensSystempayTransactionsPrelevementCBTestDbContext(
        DbContextOptions<LiensSystempayTransactionsPrelevementCBTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<LienSystempayTransactionPrelevementCBEntity> LiensSystempayTransactionsPrelevementCB { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LienSystempayTransactionPrelevementCBEntity>()
            .HasKey(e => new { e.ModuleId, e.SystempayId });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}

