using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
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
public class LotPrelevementsServiceTests
{
    private IMapper _mapper = null!;
    private LotPrelevementsService _service = null!;
    private LotsPrelevementsTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<ILogger<LotPrelevementsService>> _loggerMock = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LotsPrelevementsTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new LotsPrelevementsTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.LotsPrelevements)
            .Returns(_dbContext.LotsPrelevements);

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

        _loggerMock = new Mock<ILogger<LotPrelevementsService>>();

        _service = new LotPrelevementsService(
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


    #region CreateLotPrelevementsAsync

    [Test]
    public void CreateLotPrelevementsAsync_Should_Throw_When_Lot_Is_Null()
    {
        // Arrange
        LotPrelevements? lot = null;

        // Act
        var act = () => _service.CreateLotPrelevementsAsync(lot!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la création du lot de prelevements."));
    }

    [Test]
    public async Task CreateLotPrelevementsAsync_Should_Map_And_Add_Lot()
    {
        // Arrange
        var lot = new LotPrelevements
        {
            Id = Guid.NewGuid(),
            TransfertDate = DateTimeOffset.UtcNow,
            NombreTransactions = 3,
            SommeTotale = 300000,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            SuppressionDate = null,
            EstSupprime = false,
            SuppressionToken = Guid.NewGuid()
        };

        // Act
        var result = await _service.CreateLotPrelevementsAsync(lot, CancellationToken.None);

        // Pour que le provider InMemory "voit" l'entité dans les requêtes
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.TransfertDate.Date, Is.EqualTo(lot.TransfertDate.Date));
        Assert.That(result.NombreTransactions, Is.EqualTo(3));
        Assert.That(result.SommeTotale, Is.EqualTo(300000));

        var entityInDb = await _dbContext.LotsPrelevements.SingleAsync();
        Assert.That(entityInDb.TransfertDate.Date, Is.EqualTo(lot.TransfertDate.Date));
        Assert.That(entityInDb.NombreTransactions, Is.EqualTo(3));
        Assert.That(entityInDb.SommeTotale, Is.EqualTo(300000));
    }

    #endregion

    #region DeleteLotPrelevementsAsync

    [Test]
    public void DeleteLotPrelevementsAsync_Should_Throw_When_Lot_Not_Found()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var act = () => _service.DeleteLotPrelevementsAsync(unknownId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lot de prelevements n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression du lot de transactions."));
    }

    [Test]
    public async Task DeleteLotPrelevementsAsync_Should_Remove_Entity_And_Return_Lot()
    {
        // Arrange
        var id = Guid.NewGuid();

        var entity = new LotPrelevementsEntity
        {
            Id = id,
            TransfertDate = DateTimeOffset.UtcNow,
            NombreTransactions = 5,
            SommeTotale = 500000,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            SuppressionDate = null,
            EstSupprime = false,
            SuppressionToken = Guid.NewGuid()
        };

        _dbContext.LotsPrelevements.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.DeleteLotPrelevementsAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.Id, Is.EqualTo(id));
        Assert.That(result.NombreTransactions, Is.EqualTo(5));
        Assert.That(result.SommeTotale, Is.EqualTo(500000));

        var entry = _dbContext.Entry(entity);
        Assert.That(entry.State, Is.EqualTo(EntityState.Deleted));
    }

    #endregion

    #region GetLotPrelevementsByIdAsync

    [Test]
    public void GetLotPrelevementsByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetLotPrelevementsByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lot de prelevements n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du lot de transactions par son Id."));
    }

    [Test]
    public async Task GetLotPrelevementsByIdAsync_Should_Return_Lot_When_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        var entity = new LotPrelevementsEntity
        {
            Id = id,
            TransfertDate = DateTimeOffset.UtcNow,
            NombreTransactions = 7,
            SommeTotale = 700000,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            SuppressionDate = null,
            EstSupprime = false,
            SuppressionToken = Guid.NewGuid()
        };

        _dbContext.LotsPrelevements.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetLotPrelevementsByIdAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.Id, Is.EqualTo(id));
        Assert.That(result.NombreTransactions, Is.EqualTo(7));
        Assert.That(result.SommeTotale, Is.EqualTo(700000));
        Assert.That(result.TransfertDate.Date, Is.EqualTo(entity.TransfertDate.Date));
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour les lots de prélèvements.
/// </summary>
internal class LotsPrelevementsTestDbContext : SqliteTestDbContextBase
{
    public LotsPrelevementsTestDbContext(DbContextOptions<LotsPrelevementsTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<LotPrelevementsEntity> LotsPrelevements { get; set; } = null!;

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
