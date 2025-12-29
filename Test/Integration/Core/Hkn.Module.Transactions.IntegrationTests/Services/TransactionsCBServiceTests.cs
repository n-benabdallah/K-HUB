using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Domain.Modules.Transactions.Enums;
using Hkn.Module.Transactions.Interfaces;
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
public class TransactionsCBServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsService _service = null!;
    private TransactionsCBTestDbContext _dbContext = null!;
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

        var options = new DbContextOptionsBuilder<TransactionsCBTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsCBTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.TransactionsCB)
            .Returns(_dbContext.TransactionsCB);

        _contextMock
            .Setup(c => c.LiensSystempayTransactionsCB)
            .Returns(_dbContext.LiensSystempayTransactionsCB);

        _contextMock
            .Setup(c => c.Transactions)
            .Returns(_dbContext.Transactions);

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

    #region CreateTransactionCBAsync

    [Test]
    public void CreateTransactionCBAsync_Should_Throw_When_Transaction_Is_Null()
    {
        // Arrange
        TransactionCB? transaction = null;

        // Act
        var act = () => _service.CreateTransactionCBAsync(transaction!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la création de la transaction CB."));
    }

    [Test]
    public async Task CreateTransactionCBAsync_Should_Add_Transaction_And_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "Création CB",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var lien = new LienSystempayTransactionCB
        {
            ModuleId = moduleId,
            SystempayId = Guid.NewGuid().ToString(),
            UrlTransaction = "https://systempay.test/payment/123"
        };

        _systempayServiceMock
            .Setup(s => s.CreatePaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _service.CreateTransactionCBAsync(transaction, CancellationToken.None);

        // ✅ On simule le SaveChanges que ferait l'application
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Libelle, Is.EqualTo("Création CB"));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));

        var entityInDb = await _dbContext.TransactionsCB.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Création CB"));
        Assert.That(entityInDb.Montant, Is.EqualTo(100000));

        var lienInDb = await _dbContext.LiensSystempayTransactionsCB.SingleAsync();
        Assert.That(lienInDb.ModuleId, Is.EqualTo(moduleId));
        Assert.That(lienInDb.UrlTransaction, Is.EqualTo("https://systempay.test/payment/123"));

        _systempayServiceMock.Verify(
            s => s.CreatePaymentOrder(It.IsAny<TransactionCB>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }


    #endregion

    #region GetTransactionCBByIdAsync

    [Test]
    public void GetTransactionCBByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionCBByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération de la transaction par son Id."));
    }

    [Test]
    public async Task GetTransactionCBByIdAsync_Should_Return_TransactionCB_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Get CB",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionCBByIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("Get CB"));
    }

    #endregion

    #region UpdateTransactionCBAsync

    [Test]
    public void UpdateTransactionCBAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Inconnu",
            Montant = 200000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour de la transaction."));
    }

    [Test]
    public async Task UpdateTransactionCBAsync_Should_Throw_When_Entity_Is_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionCB
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update tentative",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a été supprimée."));
    }

    [Test]
    public async Task UpdateTransactionCBAsync_Should_Throw_When_Entity_Expired()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Expirée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Expire,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(-1)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionCB
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Le lien de la transaction a expiré."));
    }

    [Test]
    public async Task UpdateTransactionCBAsync_Should_Throw_When_Entity_Annulee()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Annulée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Annule,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionCB
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("La transaction a été annulée"));
    }

    [Test]
    public async Task UpdateTransactionCBAsync_Should_Update_Entity_And_Call_Systempay_When_Exists_In_Systempay()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Avant update",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionCB
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Après update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _systempayServiceMock
            .Setup(s => s.UpdatePaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction); // ✅ ici

        // Act
        var result = await _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(150000));

        var entityInDb = await _dbContext.TransactionsCB.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Après update"));
        Assert.That(entityInDb.Montant, Is.EqualTo(150000));

        _systempayServiceMock.Verify(
            s => s.UpdatePaymentOrder(
                It.Is<TransactionCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    [Test]
    public async Task UpdateTransactionCBAsync_Should_Not_Call_Systempay_When_Does_Not_Exist_In_Systempay()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Avant update",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionCB
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Après update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateTransactionCBAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(150000));

        _systempayServiceMock.Verify(
            s => s.UpdatePaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region CancelTransactionCBAsync

    [Test]
    public async Task CancelTransactionCBAsync_Should_Call_Systempay_And_Return_Canceled_Transaction()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "À annuler",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var canceled = new TransactionCB
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Annulée",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Annule,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.CancelPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(canceled);

        // Act
        var result = await _service.CancelTransactionCBAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Statut, Is.EqualTo(TransactionStatut.Annule));

        _systempayServiceMock.Verify(
            s => s.CancelPaymentOrder(
                It.Is<TransactionCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region CheckIfExistInSystempayAsync

    [Test]
    public async Task CheckIfExistInSystempayAsync_Should_Return_Value_From_Systempay()
    {
        // Arrange
        var id = Guid.NewGuid();

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.CheckIfExistInSystempayAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region GetSystempayStatutAsync

    [Test]
    public async Task GetSystempayStatutAsync_Should_Return_Statut_From_Systempay()
    {
        // Arrange
        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Statut",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var transactionSystempay = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = transaction.ModuleId,
            Libelle = "Systempay",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Effectue,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.GetPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactionSystempay);

        // Act
        var result = await _service.GetSystempayStatutAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result, Is.EqualTo(TransactionStatut.Effectue));

        _systempayServiceMock.Verify(
            s => s.GetPaymentOrder(
                It.Is<TransactionCB>(t => t.ModuleId == transaction.ModuleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region CheckCBLinksAsync

    [Test]
    public async Task CheckCBLinksAsync_Should_Return_Empty_List_When_No_Transactions()
    {
        // Arrange
        // Rien dans _dbContext.TransactionsCB

        // Act
        var result = await _service.CheckCBLinksAsync(CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _systempayServiceMock.Verify(
            s => s.GetPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CheckCBLinksAsync_Should_Not_Return_Suspect_When_Systempay_Statut_Matches()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "OK",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var systempayTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "OK Systempay",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.GetPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(systempayTransaction);

        // Act
        var result = await _service.CheckCBLinksAsync(CancellationToken.None);

        // Assert
        Assert.That(result, Is.Empty);

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.GetPaymentOrder(
                It.Is<TransactionCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CheckCBLinksAsync_Should_Return_Suspect_When_Systempay_Statut_Differs()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Statut local Attente",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var systempayTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "Statut Systempay Effectué",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Effectue,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _systempayServiceMock
            .Setup(s => s.GetPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(systempayTransaction);

        // Act
        var result = await _service.CheckCBLinksAsync(CancellationToken.None);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        var suspect = result.Single();
        Assert.That(suspect.ModuleId, Is.EqualTo(moduleId));
        Assert.That(suspect.Statut, Is.EqualTo(TransactionStatut.Attente)); // statut local

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.GetPaymentOrder(
                It.Is<TransactionCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CheckCBLinksAsync_Should_Return_Suspect_When_Not_Exist_In_Systempay()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "N'existe pas dans Systempay",
            Montant = 75000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            ExpirationLienDate = DateTimeOffset.UtcNow.Date.AddDays(7)
        };

        _dbContext.TransactionsCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CheckCBLinksAsync(CancellationToken.None);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        var suspect = result.Single();
        Assert.That(suspect.ModuleId, Is.EqualTo(moduleId));
        Assert.That(suspect.Montant, Is.EqualTo(75000));

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.GetPaymentOrder(
                It.IsAny<TransactionCB>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

}

/// <summary>
/// DbContext de test minimal pour les méthodes CB : TransactionsCB + LiensSystempayTransactionsCB.
/// </summary>
internal class TransactionsCBTestDbContext : SqliteTestDbContextBase
{
    public TransactionsCBTestDbContext(DbContextOptions<TransactionsCBTestDbContext> options)
        : base(options)
    {
    }

    // 🔹 DbSet base (comme en prod) pour que FilterTransactionsAsync fonctionne
    public DbSet<TransactionEntity> Transactions { get; set; } = null!;

    // 🔹 DbSet spécialisé CB (utilisé par CreateTransactionCBAsync)
    public DbSet<TransactionCBEntity> TransactionsCB { get; set; } = null!;

    public DbSet<LienSystempayTransactionCBEntity> LiensSystempayTransactionsCB { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        // Base : clé explicite (SQLite aime bien qu’on soit clair)
        modelBuilder.Entity<TransactionEntity>()
            .HasKey(e => e.Id);

        // Héritage (TPH)
        modelBuilder.Entity<TransactionCBEntity>()
            .HasBaseType<TransactionEntity>();

        // Clé composite pour le lien Systempay
        modelBuilder.Entity<LienSystempayTransactionCBEntity>()
            .HasKey(e => new { e.ModuleId, e.SystempayId });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}

