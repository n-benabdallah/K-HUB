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
public class TransactionsVirementServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsVirementTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private TransactionsService _service = null!;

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

        var options = new DbContextOptionsBuilder<TransactionsVirementTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsVirementTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.Transactions)
            .Returns(_dbContext.Transactions);

        _contextMock
            .Setup(c => c.TransactionsVirement)
            .Returns(_dbContext.TransactionsVirement);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

        // AutoMapper : TransactionProfile du module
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

    [TearDown]
    public void TearDown()
    {
        _dbContext?.Dispose();
        _connection?.Dispose();
    }

    #region CreateTransactionVirementAsync

    [Test]
    public void CreateTransactionVirementAsync_Should_Throw_When_Transaction_Is_Null()
    {
        // Arrange
        TransactionVirement? transaction = null;

        // Act
        var act = () => _service.CreateTransactionVirementAsync(transaction!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la création de la transaction virement."));
    }

    [Test]
    public async Task CreateTransactionVirementAsync_Should_Map_And_Add_Transaction()
    {
        // Arrange
        var transaction = new TransactionVirement
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Virement test",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var result = await _service.CreateTransactionVirementAsync(transaction, CancellationToken.None);

        // 👉 on force la persistance dans le provider InMemory
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Libelle, Is.EqualTo("Virement test"));
        Assert.That(result.Montant, Is.EqualTo(100000));

        // On lit depuis le contexte, en ciblant bien les virements
        var entityInDb = await _dbContext.Transactions
            .OfType<TransactionVirementEntity>()
            .SingleAsync();

        Assert.That(entityInDb.Libelle, Is.EqualTo("Virement test"));
        Assert.That(entityInDb.Montant, Is.EqualTo(100000));
        Assert.That(entityInDb.Mode, Is.EqualTo(TransactionModeEnum.Virement));
    }

    #endregion

    #region GetTransactionVirementByIdAsync

    [Test]
    public void GetTransactionVirementByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionVirementByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération de la transaction virement par son Id."));
    }

    [Test]
    public async Task GetTransactionVirementByIdAsync_Should_Return_TransactionVirement_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionVirementEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Get Virement",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionVirementByIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("Get Virement"));
        Assert.That(result.Montant, Is.EqualTo(50000));
        Assert.That(result.Mode, Is.EqualTo(TransactionMode.Virement));
    }

    #endregion

    #region UpdateTransactionVirementAsync

    [Test]
    public void UpdateTransactionVirementAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var transaction = new TransactionVirement
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Inconnu",
            Montant = 200000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionVirementAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour de la transaction virement."));
    }

    [Test]
    public async Task UpdateTransactionVirementAsync_Should_Throw_When_Entity_Is_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionVirementEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionVirement
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update tentative",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = entity.HokenRibId,
            ClientRibId = entity.ClientRibId,
            VirementDate = entity.VirementDate,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionVirementAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a été supprimée."));
    }

    [Test]
    public async Task UpdateTransactionVirementAsync_Should_Throw_When_Entity_Expired()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionVirementEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Expirée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Expire,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionVirement
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = entity.HokenRibId,
            ClientRibId = entity.ClientRibId,
            VirementDate = entity.VirementDate,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionVirementAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Le lien de la transaction a expiré."));
    }

    [Test]
    public async Task UpdateTransactionVirementAsync_Should_Throw_When_Entity_Annulee()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionVirementEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Annulée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Annule,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionVirement
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = entity.HokenRibId,
            ClientRibId = entity.ClientRibId,
            VirementDate = entity.VirementDate,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionVirementAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("La transaction a été annulée"));
    }

    [Test]
    public async Task UpdateTransactionVirementAsync_Should_Update_Entity_When_Valid()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionVirementEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Avant update",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = DateTimeOffset.UtcNow.Date,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1)
        };

        _dbContext.TransactionsVirement.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionVirement
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Après update",
            Montant = 99000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Virement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            HokenRibId = entity.HokenRibId,
            ClientRibId = entity.ClientRibId,
            VirementDate = entity.VirementDate,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var result = await _service.UpdateTransactionVirementAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(99000));

        var entityInDb = await _dbContext.TransactionsVirement.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Après update"));
        Assert.That(entityInDb.Montant, Is.EqualTo(99000));
    }

    #endregion

    #region GenerateXmlVirementsFileAsync

    [Test]
    public async Task GenerateXmlVirementsFileAsync_Should_Create_Lots_Grouped_By_VirementDate_When_No_NewDate()
    {
        // Arrange
        var debut = DateTimeOffset.UtcNow.Date;
        var fin = debut.AddDays(5);

        // Deux virements sur deux dates différentes -> 2 lots attendus
        var v1 = new TransactionVirementEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "V1",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = debut.AddDays(1),
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var v2 = new TransactionVirementEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "V2",
            Montant = 200000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = debut.AddDays(2),
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.AddRange(v1, v2);
        await _dbContext.SaveChangesAsync();

        _lotVirementsServiceMock
            .Setup(s => s.CreateLotVirementsAsync(
                It.IsAny<LotVirements>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LotVirements lot, CancellationToken _) => lot);

        _xmlSepaGeneratorServiceMock
            .Setup(s => s.GenerateXmlVirement(
                It.IsAny<List<List<TransactionVirement>>>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.GenerateXmlVirementsFileAsync(
            debut,
            fin,
            null,
            CancellationToken.None);

        // Assert : 2 lots (une date de virement par groupe)
        _lotVirementsServiceMock.Verify(
            s => s.CreateLotVirementsAsync(
                It.IsAny<LotVirements>(),
                It.IsAny<CancellationToken>()),
            Times.Exactly(2));

        // Génération XML appelée une fois avec tous les groupes
        _xmlSepaGeneratorServiceMock.Verify(
            s => s.GenerateXmlVirement(
                It.IsAny<List<List<TransactionVirement>>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // On vérifie que les virements ont été mis à jour
        var virementsInDb = await _dbContext.TransactionsVirement.ToListAsync();

        Assert.That(virementsInDb, Has.Count.EqualTo(2));
        Assert.That(virementsInDb.All(v => v.Statut == TransactionStatutEnum.Transfere), Is.True);
        Assert.That(virementsInDb.All(v => v.TransfertDate.HasValue), Is.True);
    }

    [Test]
    public async Task GenerateXmlVirementsFileAsync_Should_Create_Single_Lot_When_NewVirementDate_Provided()
    {
        // Arrange
        var debut = DateTimeOffset.UtcNow.Date;
        var fin = debut.AddDays(5);
        var newDate = debut.AddDays(10);

        var v1 = new TransactionVirementEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "V1 new date",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = debut.AddDays(1),
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var v2 = new TransactionVirementEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "V2 new date",
            Montant = 200000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Virement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            VirementDate = debut.AddDays(2),
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        _dbContext.TransactionsVirement.AddRange(v1, v2);
        await _dbContext.SaveChangesAsync();

        _lotVirementsServiceMock
            .Setup(s => s.CreateLotVirementsAsync(
                It.IsAny<LotVirements>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LotVirements lot, CancellationToken _) => lot);

        _xmlSepaGeneratorServiceMock
            .Setup(s => s.GenerateXmlVirement(
                It.IsAny<List<List<TransactionVirement>>>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.GenerateXmlVirementsFileAsync(
            debut,
            fin,
            newDate,
            CancellationToken.None);

        // Assert : un seul lot pour tous les virements
        _lotVirementsServiceMock.Verify(
            s => s.CreateLotVirementsAsync(
                It.IsAny<LotVirements>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _xmlSepaGeneratorServiceMock.Verify(
            s => s.GenerateXmlVirement(
                It.IsAny<List<List<TransactionVirement>>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        var virementsInDb = await _dbContext.TransactionsVirement.ToListAsync();

        Assert.That(virementsInDb, Has.Count.EqualTo(2));
        Assert.That(virementsInDb.All(v => v.Statut == TransactionStatutEnum.Transfere), Is.True);
        Assert.That(virementsInDb.All(v => v.TransfertDate.HasValue), Is.True);
        Assert.That(virementsInDb.All(v => v.VirementDate == newDate), Is.True);
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour les transactions virement.
/// </summary>
internal class TransactionsVirementTestDbContext : SqliteTestDbContextBase
{
    public TransactionsVirementTestDbContext(DbContextOptions<TransactionsVirementTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    public DbSet<TransactionVirementEntity> TransactionsVirement { get; set; } = null!;
}