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
public class TransactionsPrelevementCBServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsService _service = null!;
    private TransactionsPrelevementCBTestDbContext _dbContext = null!;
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
        // SQLite in-memory (relationnel) + connexion conservée ouverte pendant le test
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TransactionsPrelevementCBTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsPrelevementCBTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        // DbSet mappés sur le DbContext SQLite
        _contextMock
            .Setup(c => c.Transactions)
            .Returns(_dbContext.Transactions);

        _contextMock
            .Setup(c => c.TransactionsPrelevementCB)
            .Returns(_dbContext.TransactionsPrelevementCB);

        _contextMock
            .Setup(c => c.LiensSystempayTransactionsPrelevementCB)
            .Returns(_dbContext.LiensSystempayTransactionsPrelevementCB);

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

    #region CreateTransactionPrelevementCBAsync

    [Test]
    public void CreateTransactionPrelevementCBAsync_Should_Throw_When_Transaction_Is_Null()
    {
        // Arrange
        TransactionPrelevementCB? transaction = null;
        var email = "test@test.com";

        // Act
        var act = () => _service.CreateTransactionPrelevementCBAsync(transaction!, email, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création de la transaction prelevement CB."));
        // InnerException : AutoMapper / NRE, on ne fige pas le type
    }

    [Test]
    public async Task CreateTransactionPrelevementCBAsync_Should_Add_Transaction_And_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var email = "client@test.com";
        var abonnementId = Guid.NewGuid();

        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "Création prélèvement CB",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = abonnementId
        };

        // IMPORTANT (SQLite) : on seed les FK requises AVANT que le service ajoute l'entité
        var probeEntity = _mapper.Map<TransactionPrelevementCBEntity>(transaction);
        await EnsureRequiredPrincipalsAsync(probeEntity);

        var lien = new LienSystempayTransactionPrelevementCB
        {
            ModuleId = moduleId,
            SystempayId = Guid.NewGuid().ToString(),
            UrlTransaction = "https://systempay.test/payment/prelevement/123"
        };

        _systempayServiceMock
            .Setup(s => s.CreateAliasWithPayment(
                It.IsAny<TransactionPrelevementCB>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _service.CreateTransactionPrelevementCBAsync(transaction, email, CancellationToken.None);

        // On simule le SaveChangesAsync global
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Libelle, Is.EqualTo("Création prélèvement CB"));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));

        var baseEntity = await _dbContext.Transactions.SingleAsync();
        Assert.That(baseEntity, Is.InstanceOf<TransactionPrelevementCBEntity>());
        Assert.That(baseEntity.Libelle, Is.EqualTo("Création prélèvement CB"));
        Assert.That(baseEntity.Montant, Is.EqualTo(100000));

        var lienInDb = await _dbContext.LiensSystempayTransactionsPrelevementCB.SingleAsync();
        Assert.That(lienInDb.ModuleId, Is.EqualTo(moduleId));
        Assert.That(lienInDb.UrlTransaction, Is.EqualTo("https://systempay.test/payment/prelevement/123"));

        _systempayServiceMock.Verify(
            s => s.CreateAliasWithPayment(
                It.Is<TransactionPrelevementCB>(t => t.ModuleId == moduleId),
                email,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    #endregion

    #region GetTransactionPrelevementCBByIdAsync

    [Test]
    public void GetTransactionPrelevementCBByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionPrelevementCBByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération de la transaction par son Id."));
    }

    [Test]
    public async Task GetTransactionPrelevementCBByIdAsync_Should_Return_TransactionPrelevementCB_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Get prélèvement CB",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.CB,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionPrelevementCBByIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("Get prélèvement CB"));
    }


    #endregion

    #region UpdateTransactionPrelevementCBAsync

    [Test]
    public void UpdateTransactionPrelevementCBAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = Guid.NewGuid()
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction n'existe pas."));
        Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour de la transaction prelevement CB."));
    }

    [Test]
    public async Task UpdateTransactionPrelevementCBAsync_Should_Throw_When_Entity_Is_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(7),
            AbonnementId = entity.AbonnementId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a été supprimée."));
    }

    [Test]
    public async Task UpdateTransactionPrelevementCBAsync_Should_Throw_When_Entity_Expired()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(-1),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(1),
            AbonnementId = entity.AbonnementId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Le lien de la transaction a expiré."));
    }

    [Test]
    public async Task UpdateTransactionPrelevementCBAsync_Should_Throw_When_Entity_Annulee()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(7),
            AbonnementId = entity.AbonnementId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("La transaction a été annulée"));
    }

    [Test]
    public async Task UpdateTransactionPrelevementCBAsync_Should_Update_Entity_And_Call_Systempay_When_Exists_In_Systempay()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = entity.AbonnementId
        };

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _systempayServiceMock
            .Setup(s => s.UpdatePaymentOrder(
                It.IsAny<TransactionPrelevementCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act
        var result = await _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(150000));

        var entityInDb = await _dbContext.TransactionsPrelevementCB.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Après update"));
        Assert.That(entityInDb.Montant, Is.EqualTo(150000));

        _systempayServiceMock.Verify(
            s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.UpdatePaymentOrder(
                It.Is<TransactionPrelevementCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateTransactionPrelevementCBAsync_Should_Not_Call_Systempay_When_Does_Not_Exist_In_Systempay()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = entity.AbonnementId
        };

        _systempayServiceMock
            .Setup(s => s.CheckIfExist(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateTransactionPrelevementCBAsync(transaction, CancellationToken.None);

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(150000));

        _systempayServiceMock.Verify(
            s => s.UpdatePaymentOrder(
                It.IsAny<TransactionPrelevementCB>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region CreateAliasSystempayAsync

    [Test]
    public async Task CreateAliasSystempayAsync_Should_Call_Systempay_Service()
    {
        // Arrange
        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Alias only",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            AbonnementId = Guid.NewGuid()
        };

        var email = "alias@test.com";

        _systempayServiceMock
            .Setup(s => s.CreateAliasWithPayment(
                It.IsAny<TransactionPrelevementCB>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienSystempayTransactionPrelevementCB
            {
                ModuleId = transaction.ModuleId,
                SystempayId = Guid.NewGuid().ToString(),
                UrlTransaction = "https://systempay.test/payment/prelevement/alias"
            });

        // Act
        await _service.CreateAliasSystempayAsync(transaction, email, CancellationToken.None);

        // Assert
        _systempayServiceMock.Verify(
            s => s.CreateAliasWithPayment(
                It.Is<TransactionPrelevementCB>(t => t.ModuleId == transaction.ModuleId),
                email,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region CancelTransactionPrelevementCBAsync

    [Test]
    public async Task CancelTransactionPrelevementCBAsync_Should_Call_Systempay_And_Return_Canceled_Transaction()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementCBEntity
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
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            AbonnementId = Guid.NewGuid()
        };

        await EnsureRequiredPrincipalsAsync(entity);

        _dbContext.TransactionsPrelevementCB.Add(entity);
        await _dbContext.SaveChangesAsync();

        var canceled = new TransactionPrelevementCB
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
            EstSupprime = false,
            PrelevementDate = entity.PrelevementDate,
            AbonnementId = entity.AbonnementId
        };

        _systempayServiceMock
            .Setup(s => s.CancelPaymentOrder(
                It.IsAny<TransactionPrelevementCB>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(canceled);

        // Act
        var result = await _service.CancelTransactionPrelevementCBAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Statut, Is.EqualTo(TransactionStatut.Annule));

        _systempayServiceMock.Verify(
            s => s.CancelPaymentOrder(
                It.Is<TransactionPrelevementCB>(t => t.ModuleId == moduleId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }


    #endregion

    private async Task EnsureRequiredPrincipalsAsync(object dependent, CancellationToken ct = default)
    {
        // V3 : seed des FK requises + seed des FK optionnelles SI elles sont renseignées.
        // (Sinon SQLite plante : FK optionnelle côté EF mais valeur présente côté test => parent absent)

        var dependentEntry = _dbContext.Entry(dependent);
        var dependentWasDetached = dependentEntry.State == EntityState.Detached;

        if (dependentWasDetached)
        {
            _dbContext.Attach(dependent);
            dependentEntry.State = EntityState.Unchanged; // on ne veut pas insérer le dependent ici
        }

        var queue = new Queue<object>();
        queue.Enqueue(dependent);

        var ensured = new HashSet<string>(); // principalType + key

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            var currentEntry = _dbContext.Entry(current);
            var currentWasDetached = currentEntry.State == EntityState.Detached;

            if (currentWasDetached)
            {
                _dbContext.Attach(current);
                currentEntry.State = EntityState.Unchanged;
            }

            var currentEntityType = currentEntry.Metadata;

            foreach (var fk in currentEntityType.GetForeignKeys())
            {
                var fkProps = fk.Properties;
                var principalKeyProps = fk.PrincipalKey.Properties;

                var count = Math.Min(fkProps.Count, principalKeyProps.Count);

                // 1) Lire les valeurs FK actuelles (y compris shadow)
                var rawValues = new object?[count];
                var rawAllDefault = true;

                for (int i = 0; i < count; i++)
                {
                    var depProp = fkProps[i];

                    object? value = depProp.PropertyInfo != null
                        ? depProp.PropertyInfo.GetValue(current)
                        : currentEntry.Property(depProp.Name).CurrentValue;

                    rawValues[i] = value;

                    if (!IsNullOrDefault(value, depProp.ClrType))
                        rawAllDefault = false;
                }

                // 2) Décider si on seed cette FK :
                // - FK requise : toujours
                // - FK optionnelle : seulement si au moins une valeur est renseignée
                var fkIsRequired = fk.IsRequired; // EF Core
                if (!fkIsRequired && rawAllDefault)
                    continue;

                // 3) Construire les keyValues en complétant les trous si besoin (et écrire dans le dependent)
                var keyValues = new object?[count];

                for (int i = 0; i < count; i++)
                {
                    var depProp = fkProps[i];
                    var value = rawValues[i];

                    if (IsNullOrDefault(value, depProp.ClrType))
                    {
                        value = GetDefaultValue(depProp.ClrType, depProp.Name);

                        if (depProp.PropertyInfo != null && depProp.PropertyInfo.CanWrite)
                        {
                            depProp.PropertyInfo.SetValue(current, value);
                        }
                        else
                        {
                            currentEntry.Property(depProp.Name).CurrentValue = value;
                        }
                    }

                    keyValues[i] = value;
                }

                var principalClrType = fk.PrincipalEntityType.ClrType;

                var ensuredKey = $"{principalClrType.FullName}:{string.Join("|", keyValues.Select(v => v?.ToString() ?? "null"))}";
                if (!ensured.Add(ensuredKey))
                    continue;

                var existing = await _dbContext.FindAsync(principalClrType, keyValues!, ct);
                if (existing != null)
                {
                    queue.Enqueue(existing);
                    continue;
                }

                var principal = CreateEntityInstance(principalClrType);

                // Set des clés du principal (PK/AK) depuis la FK du dependent (shadow OK)
                for (int i = 0; i < count; i++)
                {
                    var pkProp = principalKeyProps[i];
                    SetPropertyValue(_dbContext, principal, pkProp, keyValues[i]);
                }

                // Remplir les champs NOT NULL (shadow OK)
                PopulateRequiredScalarProperties(_dbContext, principal, fk.PrincipalEntityType);

                _dbContext.Add(principal);
                queue.Enqueue(principal);
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        if (dependentWasDetached)
            _dbContext.Entry(dependent).State = EntityState.Detached;
    }

    private static bool IsNullOrDefault(object? value, Type clrType)
    {
        if (value == null)
            return true;

        var t = Nullable.GetUnderlyingType(clrType) ?? clrType;

        if (!t.IsValueType)
            return false;

        var defaultValue = Activator.CreateInstance(t);
        return Equals(value, defaultValue);
    }

    private static object CreateEntityInstance(Type clrType)
    {
        try
        {
            return Activator.CreateInstance(clrType)
                   ?? throw new InvalidOperationException($"Impossible d'instancier {clrType.FullName} (ctor null).");
        }
        catch
        {
#pragma warning disable SYSLIB0050
            return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(clrType);
#pragma warning restore SYSLIB0050
        }
    }

    private static void PopulateRequiredScalarProperties(
        DbContext db,
        object entity,
        Microsoft.EntityFrameworkCore.Metadata.IEntityType entityType)
    {
        var entry = db.Entry(entity);

        foreach (var prop in entityType.GetProperties())
        {
            if (prop.IsNullable)
                continue;

            if (prop.ValueGenerated != Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never)
                continue;

            object? currentValue;

            if (prop.PropertyInfo != null)
            {
                currentValue = prop.PropertyInfo.GetValue(entity);
                if (!IsNullOrDefault(currentValue, prop.ClrType))
                    continue;
            }
            else
            {
                currentValue = entry.Property(prop.Name).CurrentValue;
                if (!IsNullOrDefault(currentValue, prop.ClrType))
                    continue;
            }

            var defaultValue = GetDefaultValue(prop.ClrType, prop.Name);
            SetPropertyValue(db, entity, prop, defaultValue);
        }
    }

    private static void SetPropertyValue(DbContext db, object target, Microsoft.EntityFrameworkCore.Metadata.IProperty prop, object? value)
    {
        if (prop.PropertyInfo != null && prop.PropertyInfo.CanWrite)
        {
            var targetType = Nullable.GetUnderlyingType(prop.PropertyInfo.PropertyType) ?? prop.PropertyInfo.PropertyType;

            if (value == null)
            {
                if (targetType.IsValueType)
                    prop.PropertyInfo.SetValue(target, Activator.CreateInstance(targetType));
                return;
            }

            if (targetType.IsInstanceOfType(value))
            {
                prop.PropertyInfo.SetValue(target, value);
                return;
            }

            try
            {
                var converted = Convert.ChangeType(value, targetType);
                prop.PropertyInfo.SetValue(target, converted);
            }
            catch
            {
            }

            return;
        }

        db.Entry(target).Property(prop.Name).CurrentValue = value;
    }

    private static object? GetDefaultValue(Type type, string propertyName)
    {
        var t = Nullable.GetUnderlyingType(type) ?? type;

        if (t == typeof(string))
        {
            if (propertyName.Contains("Email", StringComparison.OrdinalIgnoreCase)) return "test@test.com";
            if (propertyName.Contains("Iban", StringComparison.OrdinalIgnoreCase)) return "FR7612345987650123456789014";
            if (propertyName.Contains("Bic", StringComparison.OrdinalIgnoreCase)) return "TESTFRPPXXX";
            return "TEST";
        }

        if (t == typeof(Guid)) return Guid.NewGuid();
        if (t == typeof(DateTimeOffset)) return DateTimeOffset.UtcNow;
        if (t == typeof(DateTime)) return DateTime.UtcNow;
        if (t == typeof(bool)) return false;

        if (t == typeof(int)) return 0;
        if (t == typeof(long)) return 0L;
        if (t == typeof(decimal)) return 0m;
        if (t == typeof(double)) return 0d;
        if (t == typeof(float)) return 0f;

        if (t.IsEnum) return Activator.CreateInstance(t);

        return t.IsValueType ? Activator.CreateInstance(t) : null;
    }

}

/// <summary>
/// DbContext de test pour Prélèvement CB :
/// Transactions (base) + TransactionsPrelevementCB + LiensSystempayTransactionsPrelevementCB.
/// </summary>
internal class TransactionsPrelevementCBTestDbContext : SqliteTestDbContextBase
{
    public TransactionsPrelevementCBTestDbContext(DbContextOptions<TransactionsPrelevementCBTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    public DbSet<TransactionPrelevementCBEntity> TransactionsPrelevementCB { get; set; } = null!;
    public DbSet<LienSystempayTransactionPrelevementCBEntity> LiensSystempayTransactionsPrelevementCB { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        // Base
        modelBuilder.Entity<TransactionEntity>();

        // Héritage Transaction / TransactionPrelevementCB
        modelBuilder.Entity<TransactionPrelevementCBEntity>()
            .HasBaseType<TransactionEntity>();

        // Clé composite pour le lien Systempay (ModuleId + SystempayId)
        modelBuilder.Entity<LienSystempayTransactionPrelevementCBEntity>()
            .HasKey(e => new { e.ModuleId, e.SystempayId });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}