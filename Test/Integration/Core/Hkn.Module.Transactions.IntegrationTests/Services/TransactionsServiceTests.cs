using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Interfaces;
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
public class TransactionsServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsService _service = null!;
    private TransactionsTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    private Mock<ISystempayService> _systempayServiceMock = null!;
    private Mock<ILiensSystempayTransactionsCBService> _liensSystempayTransactionsCBServiceMock = null!;
    private Mock<ILiensSystempayTransactionsPrelevementCBService> _liensSystempayTransactionsPrelevementCBServiceMock = null!;
    private Mock<ILotPrelevementsService> _lotPrelevementsServiceMock = null!;
    private Mock<ILotVirementsService> _lotVirementsServiceMock = null!;
    private Mock<IXmlSepaGeneratorService> _xmlSepaGeneratorServiceMock = null!;
    private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
    private Mock<ILogger<TransactionsService>> _loggerMock = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TransactionsTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.Transactions)
            .Returns(_dbContext.Transactions);

        _contextMock
            .Setup(c => c.TransactionsCB)
            .Returns(_dbContext.Set<TransactionCBEntity>());

        _contextMock
            .Setup(c => c.Mandats)
            .Returns(_dbContext.Mandats);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

        // AutoMapper : on charge explicitement le TransactionProfile du module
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

        // Mocks des autres dépendances (non utilisées dans ces méthodes, mais nécessaires au ctor)
        _loggerMock = new Mock<ILogger<TransactionsService>>();
        _systempayServiceMock = new Mock<ISystempayService>();
        _liensSystempayTransactionsCBServiceMock = new Mock<ILiensSystempayTransactionsCBService>();
        _liensSystempayTransactionsPrelevementCBServiceMock = new Mock<ILiensSystempayTransactionsPrelevementCBService>();
        _lotPrelevementsServiceMock = new Mock<ILotPrelevementsService>();
        _lotVirementsServiceMock = new Mock<ILotVirementsService>();
        _xmlSepaGeneratorServiceMock = new Mock<IXmlSepaGeneratorService>();
        _abonnementsServiceMock = new Mock<IAbonnementsService>();

        _service = new TransactionsService(
            _loggerMock.Object,
            _contextMock.Object,
            _mapper,
            _systempayServiceMock.Object,
            _liensSystempayTransactionsCBServiceMock.Object,
            _liensSystempayTransactionsPrelevementCBServiceMock.Object,
            _lotPrelevementsServiceMock.Object,
            _lotVirementsServiceMock.Object,
            _xmlSepaGeneratorServiceMock.Object,
            _abonnementsServiceMock.Object);
    }

    #region CreateTransactionAsync

    [TearDown]
    public void TearDown()
    {
        _dbContext?.Dispose();
        _connection?.Dispose();
    }

    [Test]
    public void CreateTransactionAsync_Should_Throw_When_Transaction_Is_Null()
    {
        // Arrange
        Transaction? transaction = null;

        // Act
        var act = () => _service.CreateTransactionAsync(transaction!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public async Task CreateTransactionAsync_Should_Map_And_Add_Transaction()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Test création",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var result = await _service.CreateTransactionAsync(transaction, CancellationToken.None);

        // Assert modèle retourné
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Libelle, Is.EqualTo("Test création"));

        // Le service ne fait PAS SaveChanges -> on regarde le ChangeTracker,
        // pas la "base" InMemory
        var entityInDb = _dbContext.Transactions.Local.Single();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Test création"));
        Assert.That(entityInDb.Montant, Is.EqualTo(100000));
    }

    #endregion

    #region SoftDeleteTransactionAsync

    [Test]
    public void SoftDeleteTransactionAsync_Should_Throw_When_Transaction_Not_Found()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var act = () => _service.SoftDeleteTransactionAsync(unknownId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction n'existe pas."));
    }

    [Test]
    public async Task SoftDeleteTransactionAsync_Should_Throw_When_Already_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var act = () => _service.SoftDeleteTransactionAsync(moduleId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a déjà été supprimée."));
    }

    [Test]
    public async Task SoftDeleteTransactionAsync_Should_Remove_Entity_And_Return_Transaction()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "À supprimer",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.SoftDeleteTransactionAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));

        // L'entité doit être marquée Deleted dans le ChangeTracker
        var entry = _dbContext.Entry(entity);
        Assert.That(entry.State, Is.EqualTo(EntityState.Deleted));
    }

    #endregion

    #region GetTransactionByIdAsync / GetTransactionByApplicationIdAsync

    [Test]
    public void GetTransactionByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction n'existe pas."));
    }

    [Test]
    public async Task GetTransactionByIdAsync_Should_Return_Transaction_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "GetById",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionByIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("GetById"));
    }

    [Test]
    public async Task GetTransactionByApplicationIdAsync_Should_Return_Transaction_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "GetByApplicationId",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionByApplicationIdAsync(appId, CancellationToken.None);

        // Assert
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("GetByApplicationId"));
    }

    #endregion

    #region UpdateTransactionAsync

    [Test]
    public void UpdateTransactionAsync_Should_Throw_When_Transaction_Not_Found()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Inconnu",
            Montant = 20000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction n'existe pas."));
    }

    [Test]
    public async Task UpdateTransactionAsync_Should_Throw_When_Entity_Is_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };
        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new Transaction
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update tentative",
            Montant = 20000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a été supprimée."));
    }

    [Test]
    public async Task UpdateTransactionAsync_Should_Throw_When_Entity_Expired()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Expire",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Expire,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };
        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new Transaction
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 20000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Le lien de la transaction a expiré."));
    }

    [Test]
    public async Task UpdateTransactionAsync_Should_Throw_When_Entity_Annulee()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Annulée",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Annule,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };
        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new Transaction
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 20000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("La transaction a été annulée"));
    }

    [Test]
    public async Task UpdateTransactionAsync_Should_Update_And_Return_Transaction_When_Valid()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Avant update",
            Montant = 10000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1)
        };
        _dbContext.Transactions.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new Transaction
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Après update",
            Montant = 99000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var result = await _service.UpdateTransactionAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(99000));

        var entityInDb = await _dbContext.Transactions.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Après update"));
        Assert.That(entityInDb.Montant, Is.EqualTo(99000));
    }

    #endregion

    #region FilterTransactionsAsync / FiltreGenerique - aperçu

    [Test]
    public async Task FilterTransactionsAsync_Should_Filter_Base_Transactions_By_Statut_Mode_Type_Devise_And_Dates()
    {
        // Arrange
        var today = DateTimeOffset.UtcNow;

        var t1 = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "Match",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today
        };

        var t2 = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "Ne matche pas (statut)",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Effectue,
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today
        };

        _dbContext.Transactions.AddRange(t1, t2);
        await _dbContext.SaveChangesAsync();

        var filtre = new TransactionFiltre
        {
            Statut = TransactionStatut.Attente,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Devise = TransactionDevise.Euro,
            DebutTransactionDate = today.Date,
            FinTransactionDate = today.Date,
            InclureSupprime = false
        };

        // Act
        var result = await _service.FilterTransactionsAsync<Transaction, TransactionFiltre>(
            filtre,
            CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].Libelle, Is.EqualTo("Match"));
    }

    [Test]
    public async Task FilterTransactionsAsync_Should_Filter_CB_By_Expiration_Date_Range()
    {
        // Arrange
        var today = DateTimeOffset.UtcNow;

        var cb1 = new TransactionCBEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "CB dans la plage",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today,
            ExpirationLienDate = today.Date.AddDays(1)
        };

        var cb2 = new TransactionCBEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "CB hors plage",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today,
            ExpirationLienDate = today.Date.AddDays(10)
        };

        _dbContext.Transactions.Add(cb1);
        _dbContext.Transactions.Add(cb2);
        await _dbContext.SaveChangesAsync();

        var filtreCB = new TransactionCBFiltre
        {
            Mode = TransactionMode.CB,
            DebutExpirationDate = today.Date,
            FinExpirationDate = today.Date.AddDays(2),
            InclureSupprime = false
        };

        // Act
        var result = await _service.FilterTransactionsAsync<TransactionCB, TransactionCBFiltre>(
            filtreCB,
            CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].Libelle, Is.EqualTo("CB dans la plage"));
    }

    [Test]
    public async Task FilterTransactionsAsync_Should_Include_SoftDeleted_When_InclureSupprime_Is_True()
    {
        // Arrange
        var today = DateTimeOffset.UtcNow;

        var active = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "Active",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today
        };

        var deleted = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = true,
            CreationDate = today,
            ModificationDate = today,
            TransactionDate = today
        };

        _dbContext.Transactions.AddRange(active, deleted);
        await _dbContext.SaveChangesAsync();

        var filtre = new TransactionFiltre
        {
            InclureSupprime = true,           // ✅ différence
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente
        };

        // Act
        var result = await _service.FilterTransactionsAsync<Transaction, TransactionFiltre>(
            filtre,
            CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(t => t.Libelle == "Active"), Is.True);
        Assert.That(result.Any(t => t.Libelle == "Supprimée"), Is.True);
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour simuler IHokenDbContext.Transactions et Mandats.
/// </summary>
internal class TransactionsTestDbContext : SqliteTestDbContextBase
{
    public TransactionsTestDbContext(DbContextOptions<TransactionsTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    public DbSet<MandatEntity> Mandats { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransactionEntity>();

        modelBuilder.Entity<TransactionCBEntity>()
            .HasBaseType<TransactionEntity>();

        modelBuilder.Entity<TransactionVirementEntity>()
            .HasBaseType<TransactionEntity>();
        modelBuilder.Entity<TransactionPrelevementCBEntity>()
            .HasBaseType<TransactionEntity>();
        modelBuilder.Entity<TransactionPrelevementSepaEntity>()
            .HasBaseType<TransactionEntity>();

        modelBuilder.Entity<MandatEntity>();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}