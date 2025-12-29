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
public class TransactionsPrelevementSepaServiceTests
{
    private IMapper _mapper = null!;
    private TransactionsService _service = null!;
    private TransactionsPrelevementSepaTestDbContext _dbContext = null!;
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

        var options = new DbContextOptionsBuilder<TransactionsPrelevementSepaTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TransactionsPrelevementSepaTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.Transactions)
            .Returns(_dbContext.Transactions);

        _contextMock
            .Setup(c => c.TransactionsPrelevementSepa)
            .Returns(_dbContext.TransactionsPrelevementSepa);

        _contextMock
            .Setup(c => c.Mandats)
            .Returns(_dbContext.Mandats);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

        // AutoMapper : profil du module Transactions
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
    public async Task TearDown()
    {
        if (_dbContext is not null)
            await _dbContext.DisposeAsync();

        if (_connection is not null)
            await _connection.DisposeAsync();
    }

    #region CreateTransactionPrelevementSepaAsync

    [Test]
    public void CreateTransactionPrelevementSepaAsync_Should_Throw_When_Transaction_Is_Null()
    {
        // Arrange
        TransactionPrelevementSepa? transaction = null;

        // Act
        var act = () => _service.CreateTransactionPrelevementSepaAsync(transaction!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création de la transaction prelevement sepa."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public async Task CreateTransactionPrelevementSepaAsync_Should_Map_And_Add_Transaction()
    {
        // Arrange
        var transaction = new TransactionPrelevementSepa
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Création SEPA",
            Montant = 100000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            MandatId = Guid.NewGuid()
        };

        // Act
        var result = await _service.CreateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // On simule le SaveChangesAsync du handler
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Libelle, Is.EqualTo("Création SEPA"));

        var entityInDb = await _dbContext.Transactions.SingleAsync();
        Assert.That(entityInDb, Is.InstanceOf<TransactionPrelevementSepaEntity>());
        Assert.That(entityInDb.Libelle, Is.EqualTo("Création SEPA"));
        Assert.That(entityInDb.Montant, Is.EqualTo(100000));
    }

    #endregion

    #region GetTransactionPrelevementSepaByIdAsync

    [Test]
    public void GetTransactionPrelevementSepaByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetTransactionPrelevementSepaByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la récupération de la transaction par son Id."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public async Task GetTransactionPrelevementSepaByIdAsync_Should_Return_Transaction_When_Found()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementSepaEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Get SEPA",
            Montant = 50000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            MandatId = Guid.NewGuid()
        };

        _dbContext.TransactionsPrelevementSepa.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetTransactionPrelevementSepaByIdAsync(moduleId, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(appId));
        Assert.That(result.ModuleId, Is.EqualTo(moduleId));
        Assert.That(result.Libelle, Is.EqualTo("Get SEPA"));
    }

    #endregion

    #region UpdateTransactionPrelevementSepaAsync

    [Test]
    public void UpdateTransactionPrelevementSepaAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var transaction = new TransactionPrelevementSepa
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Inconnu",
            Montant = 200000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            MandatId = Guid.NewGuid()
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de la transaction prelevement sepa."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public async Task UpdateTransactionPrelevementSepaAsync_Should_Throw_When_Entity_Is_Deleted()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementSepaEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Supprimée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            MandatId = Guid.NewGuid()
        };

        _dbContext.TransactionsPrelevementSepa.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementSepa
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update tentative",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            MandatId = entity.MandatId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette transaction a été supprimée."));
    }

    [Test]
    public async Task UpdateTransactionPrelevementSepaAsync_Should_Throw_When_Entity_Expired()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementSepaEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Expirée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Expire,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(-1),
            MandatId = Guid.NewGuid()
        };

        _dbContext.TransactionsPrelevementSepa.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementSepa
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(1),
            MandatId = entity.MandatId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Le lien de la transaction a expiré."));
    }

    [Test]
    public async Task UpdateTransactionPrelevementSepaAsync_Should_Throw_When_Entity_Annulee()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var entity = new TransactionPrelevementSepaEntity
        {
            Id = moduleId,
            ApplicationId = Guid.NewGuid(),
            Libelle = "Annulée",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Annule,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            MandatId = Guid.NewGuid()
        };

        _dbContext.TransactionsPrelevementSepa.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementSepa
        {
            Id = entity.ApplicationId,
            ModuleId = entity.Id,
            Libelle = "Update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            MandatId = entity.MandatId
        };

        // Act
        var act = () => _service.UpdateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("La transaction a été annulée"));
    }

    [Test]
    public async Task UpdateTransactionPrelevementSepaAsync_Should_Update_Entity_When_Valid()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionPrelevementSepaEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "Avant update",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(3),
            MandatId = Guid.NewGuid()
        };

        _dbContext.TransactionsPrelevementSepa.Add(entity);
        await _dbContext.SaveChangesAsync();

        var transaction = new TransactionPrelevementSepa
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "Après update",
            Montant = 150000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.Prelevement,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = entity.CreationDate,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5),
            MandatId = entity.MandatId
        };

        // Act
        var result = await _service.UpdateTransactionPrelevementSepaAsync(transaction, CancellationToken.None);

        // On simule le SaveChangesAsync
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result.Libelle, Is.EqualTo("Après update"));
        Assert.That(result.Montant, Is.EqualTo(150000));

        var entityInDb = await _dbContext.TransactionsPrelevementSepa.SingleAsync();
        Assert.That(entityInDb.Libelle, Is.EqualTo("Après update"));
        Assert.That(entityInDb.Montant, Is.EqualTo(150000));
    }

    #endregion

    #region GenerateXmlPrelevementsFileAsync

    [Test]
    public async Task GenerateXmlPrelevementsFileAsync_Should_Create_Lots_And_Call_XmlGenerator_When_No_NewDate()
    {
        // Arrange
        var ics = "ICS-TEST";
        var debut = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        var fin = debut.AddDays(5);

        // Mandat "first" (DernierPrelevementDate null)
        var mandatFirst = new MandatEntity
        {
            Id = Guid.NewGuid(),
            RumId = "RUM-FIRST",
            HokenRibId = Guid.NewGuid(),
            ICS = ics,
            EstSupprime = false,
            EstActif = true, // ✅ IMPORTANT : sinon filtré (InclureNonActif=false)
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        // Mandat "recurr" (DernierPrelevementDate non null)
        var mandatRecurr = new MandatEntity
        {
            Id = Guid.NewGuid(),
            RumId = "RUM-RECURR",
            HokenRibId = Guid.NewGuid(),
            ICS = ics,
            EstSupprime = false,
            EstActif = true, // ✅ IMPORTANT : sinon filtré (InclureNonActif=false)
            DernierPrelevementDate = debut.AddDays(-10),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var tFirst = new TransactionPrelevementSepaEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "First",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = debut.AddDays(1),
            HokenRibId = mandatFirst.HokenRibId,
            MandatId = mandatFirst.Id
        };

        var tRecurr = new TransactionPrelevementSepaEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "Recurr",
            Montant = 200000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = debut.AddDays(2),
            HokenRibId = mandatRecurr.HokenRibId,
            MandatId = mandatRecurr.Id
        };

        _dbContext.Mandats.AddRange(mandatFirst, mandatRecurr);
        _dbContext.TransactionsPrelevementSepa.AddRange(tFirst, tRecurr);
        await _dbContext.SaveChangesAsync();

        _lotPrelevementsServiceMock
            .Setup(s => s.CreateLotPrelevementsAsync(
                It.IsAny<LotPrelevements>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LotPrelevements lot, CancellationToken _) => lot);

        _xmlSepaGeneratorServiceMock
            .Setup(s => s.GenerateXmlPrelevement(
                It.IsAny<List<List<TransactionPrelevementSepa>>>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.GenerateXmlPrelevementsFileAsync(
            ics,
            "FR76TESTIBAN",
            debut,
            fin,
            null,
            CancellationToken.None);

        // Assert : 2 lots créés (first + recurr)
        _lotPrelevementsServiceMock.Verify(
            s => s.CreateLotPrelevementsAsync(
                It.IsAny<LotPrelevements>(),
                It.IsAny<CancellationToken>()),
            Times.Exactly(2));

        _xmlSepaGeneratorServiceMock.Verify(
            s => s.GenerateXmlPrelevement(
                It.IsAny<List<List<TransactionPrelevementSepa>>>(),
                true,
                It.IsAny<CancellationToken>()),
            Times.Once);

        _xmlSepaGeneratorServiceMock.Verify(
            s => s.GenerateXmlPrelevement(
                It.IsAny<List<List<TransactionPrelevementSepa>>>(),
                false,
                It.IsAny<CancellationToken>()),
            Times.Once);

        var transactionsInDb = await _dbContext.TransactionsPrelevementSepa.ToListAsync();

        Assert.That(transactionsInDb, Has.Count.EqualTo(2));
        Assert.That(transactionsInDb.All(t => t.Statut == TransactionStatutEnum.Transfere), Is.True);
        Assert.That(transactionsInDb.All(t => t.TransfertDate.HasValue), Is.True);
    }

    [Test]
    public async Task GenerateXmlPrelevementsFileAsync_Should_Create_Single_Lot_When_NewPrelevementDate_Is_Provided()
    {
        // Arrange
        var ics = "ICS-TEST-2";
        var debut = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        var fin = debut.AddDays(5);
        var newDate = debut.AddDays(10);

        var mandatFirst = new MandatEntity
        {
            Id = Guid.NewGuid(),
            RumId = "RUM-FIRST-NEWDATE",
            HokenRibId = Guid.NewGuid(),
            ICS = ics,
            EstSupprime = false,
            EstActif = true, // ✅ IMPORTANT : sinon filtré (InclureNonActif=false)
            DernierPrelevementDate = null,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var tFirst = new TransactionPrelevementSepaEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "First - new date",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = debut.AddDays(1),
            HokenRibId = mandatFirst.HokenRibId,
            MandatId = mandatFirst.Id
        };

        _dbContext.Mandats.Add(mandatFirst);
        _dbContext.TransactionsPrelevementSepa.Add(tFirst);
        await _dbContext.SaveChangesAsync();

        _lotPrelevementsServiceMock
            .Setup(s => s.CreateLotPrelevementsAsync(
                It.IsAny<LotPrelevements>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((LotPrelevements lot, CancellationToken _) => lot);

        _xmlSepaGeneratorServiceMock
            .Setup(s => s.GenerateXmlPrelevement(
                It.IsAny<List<List<TransactionPrelevementSepa>>>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.GenerateXmlPrelevementsFileAsync(
            ics,
            "FR76TESTIBAN",
            debut,
            fin,
            newDate,
            CancellationToken.None);

        // Assert : 1 lot (first uniquement)
        _lotPrelevementsServiceMock.Verify(
            s => s.CreateLotPrelevementsAsync(
                It.IsAny<LotPrelevements>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _xmlSepaGeneratorServiceMock.Verify(
            s => s.GenerateXmlPrelevement(
                It.IsAny<List<List<TransactionPrelevementSepa>>>(),
                true,
                It.IsAny<CancellationToken>()),
            Times.Once);

        var transactionsInDb = await _dbContext.TransactionsPrelevementSepa.ToListAsync();

        Assert.That(transactionsInDb, Has.Count.EqualTo(1));

        var t = transactionsInDb.Single();
        Assert.That(t.Statut, Is.EqualTo(TransactionStatutEnum.Transfere));
        Assert.That(t.TransfertDate.HasValue, Is.True);
        Assert.That(t.PrelevementDate, Is.EqualTo(newDate));
    }

    #endregion

    #region TansactionsPrelevees

    [Test]
    public async Task TansactionsPrelevees_Should_Update_DernierPrelevementDate_For_Matching_Mandats()
    {
        // Arrange
        var datePrelevement = DateTimeOffset.UtcNow;

        var hokenRib1 = Guid.NewGuid();
        var hokenRib2 = Guid.NewGuid();

        var mandat1 = new MandatEntity
        {
            Id = Guid.NewGuid(),
            RumId = "RUM-1",
            HokenRibId = hokenRib1,
            ICS = "ICS1",
            EstSupprime = false,
            EstActif = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var mandat2 = new MandatEntity
        {
            Id = Guid.NewGuid(),
            RumId = "RUM-2",
            HokenRibId = hokenRib2,
            ICS = "ICS2",
            EstSupprime = false,
            EstActif = true,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow
        };

        var t1 = new TransactionPrelevementSepaEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "T1",
            Montant = 100000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = datePrelevement,
            HokenRibId = hokenRib1,
            MandatId = mandat1.Id
        };

        var t2 = new TransactionPrelevementSepaEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Libelle = "T2",
            Montant = 200000,
            Devise = TransactionDeviseEnum.Euro,
            Mode = TransactionModeEnum.Prelevement,
            Type = TransactionTypeEnum.Debit,
            Statut = TransactionStatutEnum.Attente,
            EstSupprime = false,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            PrelevementDate = datePrelevement,
            HokenRibId = hokenRib2,
            MandatId = mandat2.Id
        };

        _dbContext.Mandats.AddRange(mandat1, mandat2);
        _dbContext.TransactionsPrelevementSepa.AddRange(t1, t2);
        await _dbContext.SaveChangesAsync();

        var idsTransactionsPrelevees = new List<Guid> { t1.Id };

        // Act
        await _service.TansactionsPrelevees(idsTransactionsPrelevees, datePrelevement, CancellationToken.None);

        // On persiste les modifications éventuelles
        await _dbContext.SaveChangesAsync();

        // Assert
        var mandat1Updated = await _dbContext.Mandats.SingleAsync(m => m.Id == mandat1.Id);
        var mandat2Updated = await _dbContext.Mandats.SingleAsync(m => m.Id == mandat2.Id);

        Assert.That(mandat1Updated.DernierPrelevementDate, Is.EqualTo(datePrelevement));
        Assert.That(mandat2Updated.DernierPrelevementDate, Is.Null);
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour les méthodes SEPA :
/// Transactions (base) + TransactionsPrelevementSepa + Mandats.
/// </summary>
internal class TransactionsPrelevementSepaTestDbContext : SqliteTestDbContextBase
{
    public TransactionsPrelevementSepaTestDbContext(DbContextOptions<TransactionsPrelevementSepaTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    public DbSet<TransactionPrelevementSepaEntity> TransactionsPrelevementSepa { get; set; } = null!;
    public DbSet<MandatEntity> Mandats { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransactionEntity>();

        modelBuilder.Entity<TransactionPrelevementSepaEntity>()
            .HasBaseType<TransactionEntity>();

        modelBuilder.Entity<MandatEntity>();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
