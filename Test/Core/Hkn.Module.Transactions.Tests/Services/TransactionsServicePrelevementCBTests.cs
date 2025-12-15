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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Transactions.Tests.Services;

[TestFixture]
public class TransactionsServicePrelevementCBTests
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

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<TransactionsPrelevementCBTestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new TransactionsPrelevementCBTestDbContext(options);

        _contextMock = new Mock<IHokenDbContext>();

        // DbSet mappés sur le DbContext InMemory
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
            AbonnementId = Guid.NewGuid()
        };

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

        // L'entité est ajoutée dans le DbSet de base Transactions
        var baseEntity = await _dbContext.Transactions.SingleAsync();
        Assert.That(baseEntity, Is.InstanceOf<TransactionPrelevementCBEntity>());
        Assert.That(baseEntity.Libelle, Is.EqualTo("Création prélèvement CB"));
        Assert.That(baseEntity.Montant, Is.EqualTo(100000));

        // Le lien est bien enregistré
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
}

/// <summary>
/// DbContext de test pour Prélèvement CB :
/// Transactions (base) + TransactionsPrelevementCB + LiensSystempayTransactionsPrelevementCB.
/// </summary>
internal class TransactionsPrelevementCBTestDbContext : DbContext
{
    public TransactionsPrelevementCBTestDbContext(DbContextOptions<TransactionsPrelevementCBTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    public DbSet<TransactionPrelevementCBEntity> TransactionsPrelevementCB { get; set; } = null!;
    public DbSet<LienSystempayTransactionPrelevementCBEntity> LiensSystempayTransactionsPrelevementCB { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Héritage Transaction / TransactionPrelevementCB
        modelBuilder.Entity<TransactionEntity>();
        modelBuilder.Entity<TransactionPrelevementCBEntity>()
            .HasBaseType<TransactionEntity>();

        // Clé pour le lien Systempay (adaptée à ton modèle réel si besoin)
        modelBuilder.Entity<LienSystempayTransactionPrelevementCBEntity>()
            .HasKey(l => l.ModuleId);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
