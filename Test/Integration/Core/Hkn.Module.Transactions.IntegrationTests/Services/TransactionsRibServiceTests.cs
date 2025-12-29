using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Common.Enums;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.IntegrationTests.Common;
using Hkn.Module.TransactionsRib.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Transactions.IntegrationTests.Services;

[TestFixture]
public class TransactionsRibServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsRibService _service = null!;
    private TransactionsRibTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<ILogger<TransactionsRibService>> _loggerMock = null!; 
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TransactionsRibTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsRibTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.TransactionsRib)
            .Returns(_dbContext.TransactionsRib);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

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

        _loggerMock = new Mock<ILogger<TransactionsRibService>>();

        _service = new TransactionsRibService(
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

    #region CreateTransactionRibAsync

    [Test]
    public void CreateTransactionRibAsync_Should_Throw_When_TransactionRib_Is_Null()
    {
        // Arrange
        TransactionRib? rib = null;

        // Act
        var act = () => _service.CreateTransactionRibAsync(rib!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la création du RIB."));
    }

    [Test]
    public async Task CreateTransactionRibAsync_Should_Map_And_Add_TransactionRib()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var rib = new TransactionRib
        {
            Id = Guid.NewGuid(),
            Iban = "FR7612345678900000000000000",
            Bic = "BDFEFRPPXXX",
            Titulaire = "Titulaire Test",
            Domiciliation = "Banque Test",
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Act
        var result = await _service.CreateTransactionRibAsync(rib, CancellationToken.None);
        await _dbContext.SaveChangesAsync(); // important pour que SingleAsync trouve quelque chose

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Iban, Is.EqualTo("FR7612345678900000000000000"));
        Assert.That(result.Bic, Is.EqualTo("BDFEFRPPXXX"));

        var entityInDb = await _dbContext.TransactionsRib.SingleAsync();
        Assert.That(entityInDb.Iban, Is.EqualTo("FR7612345678900000000000000"));
        Assert.That(entityInDb.Bic, Is.EqualTo("BDFEFRPPXXX"));
        Assert.That(entityInDb.EstSupprime, Is.False);
    }

    #endregion

    #region SoftDeleteTransactionRibAsync

    [Test]
    public void SoftDeleteTransactionRibAsync_Should_Throw_When_Rib_Not_Found()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var act = () => _service.SoftDeleteTransactionRibAsync(unknownId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce RIB n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression du RIB."));
    }

    [Test]
    public async Task SoftDeleteTransactionRibAsync_Should_Throw_When_Already_Deleted()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionRibEntity
        {
            Id = id,
            Iban = "FR7611111111111111111111111",
            Bic = "BICFRPPXXX",
            Titulaire = "RIB supprimé",
            Domiciliation = "Banque X",
            EstSupprime = true,
            CreationDate = now,
            ModificationDate = now
        };

        _dbContext.TransactionsRib.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var act = () => _service.SoftDeleteTransactionRibAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce RIB a déjà été supprimé."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression du RIB."));
    }

    [Test]
    public async Task SoftDeleteTransactionRibAsync_Should_Remove_Entity_And_Return_TransactionRib()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionRibEntity
        {
            Id = id,
            Iban = "FR7699999999999999999999999",
            Bic = "BICFRPPYYY",
            Titulaire = "RIB à supprimer",
            Domiciliation = "Banque Y",
            EstSupprime = false,
            CreationDate = now,
            ModificationDate = now
        };

        _dbContext.TransactionsRib.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.SoftDeleteTransactionRibAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.Iban, Is.EqualTo("FR7699999999999999999999999"));

        var entry = _dbContext.Entry(entity);
        Assert.That(entry.State, Is.EqualTo(EntityState.Deleted));
    }

    #endregion

    #region GetTransactionRibByIdAsync

    [Test]
    public void GetTransactionRibByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionRibByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce RIB n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du RIB par son Id."));
    }

    [Test]
    public async Task GetTransactionRibByIdAsync_Should_Return_Rib_When_Found()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionRibEntity
        {
            Id = id,
            Iban = "FR7612340000000000000000000",
            Bic = "BICFRPPZZZ",
            Titulaire = "RIB existant",
            Domiciliation = "Banque Z",
            EstSupprime = false,
            CreationDate = now,
            ModificationDate = now
        };

        _dbContext.TransactionsRib.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionRibByIdAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.Iban, Is.EqualTo("FR7612340000000000000000000"));
        Assert.That(result.Bic, Is.EqualTo("BICFRPPZZZ"));
        Assert.That(result.Titulaire, Is.EqualTo("RIB existant"));
    }

    #endregion

    #region UpdateTransactionRibAsync

    [Test]
    public void UpdateTransactionRibAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var rib = new TransactionRib
        {
            Id = Guid.NewGuid(),
            Iban = "FR7600000000000000000000000",
            Bic = "BICFRPP000",
            Titulaire = "Inconnu",
            Domiciliation = "Banque inconnue",
            CreationDate = now,
            ModificationDate = now,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionRibAsync(rib, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce RIB n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors du mise à jour du RIB."));
    }

    [Test]
    public async Task UpdateTransactionRibAsync_Should_Throw_When_Entity_Deleted()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionRibEntity
        {
            Id = id,
            Iban = "FR7611110000000000000000000",
            Bic = "BICFRPP111",
            Titulaire = "RIB supprimé",
            Domiciliation = "Banque 1",
            EstSupprime = true,
            CreationDate = now,
            ModificationDate = now
        };

        _dbContext.TransactionsRib.Add(entity);
        await _dbContext.SaveChangesAsync();

        var rib = new TransactionRib
        {
            Id = id,
            Iban = "FR7611110000000000000000000",
            Bic = "BICFRPP111",
            Titulaire = "Maj impossible",
            Domiciliation = "Banque 1",
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionRibAsync(rib, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce RIB a été supprimé."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors du mise à jour du RIB."));
    }

    [Test]
    public async Task UpdateTransactionRibAsync_Should_Update_Entity_When_Valid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionRibEntity
        {
            Id = id,
            Iban = "FR761234OLD000000000000000",
            Bic = "BICOLD000",
            Titulaire = "Ancien titulaire",
            Domiciliation = "Ancienne banque",
            EstSupprime = false,
            CreationDate = now.AddDays(-10),
            ModificationDate = now.AddDays(-10)
        };

        _dbContext.TransactionsRib.Add(entity);
        await _dbContext.SaveChangesAsync();

        var rib = new TransactionRib
        {
            Id = id,
            Iban = "FR761234NEW000000000000000",
            Bic = "BICNEW000",
            Titulaire = "Nouveau titulaire",
            Domiciliation = "Nouvelle banque",
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var result = await _service.UpdateTransactionRibAsync(rib, CancellationToken.None);
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result.Iban, Is.EqualTo("FR761234NEW000000000000000"));
        Assert.That(result.Bic, Is.EqualTo("BICNEW000"));
        Assert.That(result.Titulaire, Is.EqualTo("Nouveau titulaire"));

        var entityInDb = await _dbContext.TransactionsRib.SingleAsync();
        Assert.That(entityInDb.Iban, Is.EqualTo("FR761234NEW000000000000000"));
        Assert.That(entityInDb.Bic, Is.EqualTo("BICNEW000"));
        Assert.That(entityInDb.Titulaire, Is.EqualTo("Nouveau titulaire"));
    }

    #endregion

    #region FilterTransactionsRibsAsync

    [Test]
    public async Task FilterTransactionsRibsAsync_Should_Filter_By_Criteria()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var today = new DateTimeOffset(now.Date, TimeSpan.Zero);

        var ribMatch = new TransactionRibEntity
        {
            Id = Guid.NewGuid(),
            Iban = "FR7612345678900000000000001",
            Bic = "BICFRPPAAA",
            Titulaire = "Titulaire Match",
            Domiciliation = "Banque Match",
            SuppressionToken = Guid.NewGuid(),
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            SuppressionDate = null
        };

        var ribOther = new TransactionRibEntity
        {
            Id = Guid.NewGuid(),
            Iban = "FR7699999999999999999999999",
            Bic = "BICFRPPBBB",
            Titulaire = "Autre",
            Domiciliation = "Autre banque",
            SuppressionToken = Guid.NewGuid(),
            EstSupprime = true,
            CreationDate = today,
            ModificationDate = today,
            SuppressionDate = today
        };

        _dbContext.TransactionsRib.AddRange(ribMatch, ribOther);
        await _dbContext.SaveChangesAsync();

        var filtre = new TransactionRibFiltre
        {
            InclureSupprime = false,
            Iban = ribMatch.Iban,
            Bic = ribMatch.Bic,
            Titulaire = ribMatch.Titulaire,
            Domiciliation = "Banque Match",
            SuppressionToken = ribMatch.SuppressionToken,
            CreationDate = ribMatch.CreationDate,
            ModificationDate = ribMatch.ModificationDate,
            SuppressionDate = null
        };

        // Gestion éventuelle du filtre.Type si présent et Enum
        var typeProp = typeof(TransactionRibFiltre).GetProperty("Type");
        if (typeProp != null && typeProp.PropertyType.IsEnum)
        {
            var values = Enum.GetValues(typeProp.PropertyType);
            if (values.Length > 0)
            {
                var firstAppValue = values.GetValue(0)!;
                typeProp.SetValue(filtre, firstAppValue);

                var domainType = _mapper.Map<CoordonneesBancairesTypeEnum>(firstAppValue);
                ribMatch.Type = domainType;
                ribOther.Type = domainType; // ou un autre si tu veux tester le non-match sur Type
                await _dbContext.SaveChangesAsync();
            }
        }

        // Act
        var result = await _service.FilterTransactionsRibsAsync(filtre, CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].Iban, Is.EqualTo(ribMatch.Iban));
        Assert.That(result[0].Bic, Is.EqualTo(ribMatch.Bic));
        Assert.That(result[0].Titulaire, Is.EqualTo(ribMatch.Titulaire));
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour TransactionsRib.
/// </summary>
internal class TransactionsRibTestDbContext : SqliteTestDbContextBase
{
    public TransactionsRibTestDbContext(DbContextOptions<TransactionsRibTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionRibEntity> TransactionsRib { get; set; } = null!;

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
