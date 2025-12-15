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
public class AbonnementsServiceTests
{
    private IMapper _mapper = null!;
    private AbonnementsService _service = null!;
    private AbonnementsTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    private Mock<ISystempayService> _systempayServiceMock = null!;
    private Mock<ICBInfosService> _cbInfosServiceMock = null!;
    private Mock<ILogger<AbonnementsService>> _loggerMock = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<AbonnementsTestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AbonnementsTestDbContext(options);

        _contextMock = new Mock<IHokenDbContext>();

        _contextMock
            .Setup(c => c.Abonnements)
            .Returns(_dbContext.Abonnements);

        _contextMock
            .Setup(c => c.LiensSystempayAbonnements)
            .Returns(_dbContext.LiensSystempayAbonnements);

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

        _loggerMock = new Mock<ILogger<AbonnementsService>>();
        _systempayServiceMock = new Mock<ISystempayService>();
        _cbInfosServiceMock = new Mock<ICBInfosService>();

        _service = new AbonnementsService(
            _loggerMock.Object,
            _systempayServiceMock.Object,
            _cbInfosServiceMock.Object,
            _contextMock.Object,
            _mapper);
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext?.Dispose();
    }

    #region CreateAbonnementAsync

    [Test]
    public void CreateAbonnementAsync_Should_Throw_When_Abonnement_Is_Null()
    {
        // Arrange
        Abonnement? abonnement = null;

        // Act
        var act = () => _service.CreateAbonnementAsync(abonnement!, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création de l'abonnement"));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public async Task CreateAbonnementAsync_Should_Map_And_Add_Abonnement()
    {
        // Arrange
        var abonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantInitial = 100000,
            MontantRecurrent = 50000,
            DebutDate = DateTimeOffset.UtcNow,
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            CBInfosId = Guid.NewGuid(),
            EstActif = true
        };

        // Act
        var result = await _service.CreateAbonnementAsync(abonnement, CancellationToken.None);

        // Assert sur le retour du service
        Assert.That(result, Is.Not.Null);
        Assert.That(result.MontantInitial, Is.EqualTo(100000));
        Assert.That(result.Frequence, Is.EqualTo(AbonnementFrequence.Mensuel));

        // ✅ Simuler la persistance EF Core
        await _dbContext.SaveChangesAsync();

        // Assert sur la BDD InMemory
        var entityInDb = await _dbContext.Abonnements.SingleAsync();
        Assert.That(entityInDb.MontantInitial, Is.EqualTo(100000));
        Assert.That(entityInDb.Frequence, Is.EqualTo(Hkn.Domain.Modules.Transactions.Enums.AbonnementFrequenceEnum.Mensuel));
    }

    #endregion

    #region GetAbonnementByIdAsync

    [Test]
    public void GetAbonnementByIdAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.GetAbonnementByIdAsync(id, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la récupération du mandat par son Id."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'existe pas."));
    }

    [Test]
    public async Task GetAbonnementByIdAsync_Should_Return_Abonnement_When_Found()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var cbInfosId = Guid.NewGuid();

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            CBInfosId = cbInfosId,
            EstActif = true
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetAbonnementByIdAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.Id, Is.EqualTo(id));
        Assert.That(result.MontantInitial, Is.EqualTo(100000));
        Assert.That(result.MontantRecurrent, Is.EqualTo(200000));
        Assert.That(result.Frequence, Is.EqualTo(AbonnementFrequence.Mensuel));
        Assert.That(result.CBInfosId, Is.EqualTo(cbInfosId));
    }

    #endregion

    #region UpdateAbonnementAsync

    [Test]
    public void UpdateAbonnementAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var abonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = DateTimeOffset.UtcNow.Date,
            FinDate = DateTimeOffset.UtcNow.Date.AddYears(1),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            EstActif = true
        };

        // Act
        var act = () => _service.UpdateAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'existe pas."));
    }

    [Test]
    public async Task UpdateAbonnementAsync_Should_Throw_When_Entity_Inactive()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = false
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 150000,
            MontantRecurrent = 250000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequence.Trimestriel,
            PrelevementJour = 10,
            EstActif = false
        };

        // Act
        var act = () => _service.UpdateAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'est plus actif."));
    }

    [Test]
    public async Task UpdateAbonnementAsync_Should_Update_Entity_When_Valid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = true
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 150000,
            MontantRecurrent = 250000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(2),
            Frequence = AbonnementFrequence.Trimestriel,
            PrelevementJour = 10,
            EstActif = true
        };

        // Act
        var result = await _service.UpdateAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        Assert.That(result.MontantInitial, Is.EqualTo(150000));
        Assert.That(result.MontantRecurrent, Is.EqualTo(250000));
        Assert.That(result.Frequence, Is.EqualTo(AbonnementFrequence.Trimestriel));

        var entityInDb = await _dbContext.Abonnements.SingleAsync();
        Assert.That(entityInDb.MontantInitial, Is.EqualTo(150000));
        Assert.That(entityInDb.Frequence, Is.EqualTo(AbonnementFrequenceEnum.Trimestriel));
    }

    #endregion

    #region UpdateSubscriptionAsync

    [Test]
    public async Task UpdateSubscriptionAsync_Should_Throw_When_Entity_Not_Found()
    {
        // Arrange
        var abonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = DateTimeOffset.UtcNow.Date,
            FinDate = DateTimeOffset.UtcNow.Date.AddYears(1),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            CBInfosId = Guid.NewGuid(),
            EstActif = true
        };

        // Act
        var act = () => _service.UpdateSubscriptionAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'existe pas."));
    }

    [Test]
    public async Task UpdateSubscriptionAsync_Should_Throw_When_Entity_Inactive()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = false
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 150000,
            MontantRecurrent = 250000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(2),
            Frequence = AbonnementFrequence.Trimestriel,
            PrelevementJour = 10,
            CBInfosId = Guid.NewGuid(),
            EstActif = false
        };

        // Act
        var act = () => _service.UpdateSubscriptionAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'est plus actif."));
    }

    [Test]
    public async Task UpdateSubscriptionAsync_Should_Throw_When_No_CBInfosId()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = true
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 150000,
            MontantRecurrent = 250000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(2),
            Frequence = AbonnementFrequence.Trimestriel,
            PrelevementJour = 10,
            CBInfosId = null,
            EstActif = true
        };

        // Act
        var act = () => _service.UpdateSubscriptionAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'a pas d'alias"));
    }

    [Test]
    public async Task UpdateSubscriptionAsync_Should_Call_CbInfos_And_Systempay_And_Add_Lien_When_Valid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var cbInfosId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            CBInfosId = cbInfosId,
            EstActif = true
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 150000,
            MontantRecurrent = 250000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(2),
            Frequence = AbonnementFrequence.Trimestriel,
            PrelevementJour = 10,
            CBInfosId = cbInfosId,
            EstActif = true
        };

        var cbInfos = new CBInfos
        {
            Id = cbInfosId,
            Alias = "ALIAS-001",
            Pan = "XXXX",
            EstActif = true,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(3)
        };

        var lien = new LienSystempayAbonnement
        {
            ModuleId = id,
            SystempayId = Guid.NewGuid().ToString(),
            Alias = cbInfos.Alias
        };

        _cbInfosServiceMock
            .Setup(s => s.GetCBInfosByIdAsync(cbInfosId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cbInfos);

        _systempayServiceMock
            .Setup(s => s.UpdateSubscription(abonnement, cbInfos.Alias, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _service.UpdateSubscriptionAsync(abonnement, CancellationToken.None);

        // Assert
        Assert.That(result.MontantInitial, Is.EqualTo(150000));
        Assert.That(result.MontantRecurrent, Is.EqualTo(250000));

        // ✅ On simule le commit des changements
        await _dbContext.SaveChangesAsync();

        var lienInDb = await _dbContext.LiensSystempayAbonnements.SingleAsync();
        Assert.That(lienInDb.ModuleId, Is.EqualTo(abonnement.Id));
        Assert.That(lienInDb.ModuleId, Is.EqualTo(id));
        Assert.That(lienInDb.Alias, Is.EqualTo("ALIAS-001"));

        _cbInfosServiceMock.Verify(
            s => s.GetCBInfosByIdAsync(cbInfosId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.UpdateSubscription(abonnement, "ALIAS-001", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region StartAbonnementAsync

    [Test]
    public async Task StartAbonnementAsync_Should_Throw_When_Inactive()
    {
        // Arrange
        var abonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = DateTimeOffset.UtcNow.Date,
            FinDate = DateTimeOffset.UtcNow.Date.AddYears(1),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            EstActif = false
        };

        // Act
        var act = () => _service.StartAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors du démarrage de l'abonnement"));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'est plus actif."));
    }

    [Test]
    public async Task StartAbonnementAsync_Should_Throw_When_No_CBInfos()
    {
        // Arrange
        var abonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = DateTimeOffset.UtcNow.Date,
            FinDate = DateTimeOffset.UtcNow.Date.AddYears(1),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            EstActif = true,
            CBInfosId = null
        };

        // Act
        var act = () => _service.StartAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors du démarrage de l'abonnement"));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement ne possède pas d'infos cb"));
    }

    [Test]
    public async Task StartAbonnementAsync_Should_Call_CbInfos_And_Systempay_And_Add_Lien_When_Valid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var cbInfosId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var abonnement = new Abonnement
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequence.Mensuel,
            PrelevementJour = 5,
            CBInfosId = cbInfosId,
            EstActif = true
        };

        var cbInfos = new CBInfos
        {
            Id = cbInfosId,
            Alias = "ALIAS-ABC",
            Pan = "XXXX",
            EstActif = true,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(3)
        };

        var lien = new LienSystempayAbonnement
        {
            ModuleId = id,
            SystempayId = Guid.NewGuid().ToString(),
            Alias = "ALIAS-ABC"
        };

        _cbInfosServiceMock
            .Setup(s => s.GetCBInfosByIdAsync(cbInfosId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cbInfos);

        _systempayServiceMock
            .Setup(s => s.CreateSubscription(abonnement, "ALIAS-ABC", It.IsAny<CancellationToken>()))
            .ReturnsAsync(lien);

        // Act
        var result = await _service.StartAbonnementAsync(abonnement, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(id));

        // ✅ commit virtuel
        await _dbContext.SaveChangesAsync();

        var lienInDb = await _dbContext.LiensSystempayAbonnements.SingleAsync();
        Assert.That(lienInDb.ModuleId, Is.EqualTo(id));
        Assert.That(lienInDb.Alias, Is.EqualTo("ALIAS-ABC"));

        _cbInfosServiceMock.Verify(
            s => s.GetCBInfosByIdAsync(cbInfosId, It.IsAny<CancellationToken>()),
            Times.Once);

        _systempayServiceMock.Verify(
            s => s.CreateSubscription(abonnement, "ALIAS-ABC", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region CancelAbonnementAsync

    [Test]
    public async Task CancelAbonnementAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var act = () => _service.CancelAbonnementAsync(id, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors du démarrage de l'abonnement"));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'existe pas."));
    }

    [Test]
    public async Task CancelAbonnementAsync_Should_Throw_When_Already_Inactive()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = false
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        // Act
        var act = () => _service.CancelAbonnementAsync(id, CancellationToken.None);

        // Assert
        var ex = NUnit.Framework.Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors du démarrage de l'abonnement"));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cet abonnement n'est déjà plus actif."));
    }

    [Test]
    public async Task CancelAbonnementAsync_Should_Set_Inactive_And_Call_Systempay()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            EstActif = true
        };

        _dbContext.Abonnements.Add(entity);
        await _dbContext.SaveChangesAsync();

        _systempayServiceMock
            .Setup(s => s.CancelSubscription(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.CancelAbonnementAsync(id, CancellationToken.None);

        // Assert
        Assert.That(result.EstActif, Is.False);

        var entityInDb = await _dbContext.Abonnements.SingleAsync();
        Assert.That(entityInDb.EstActif, Is.False);

        _systempayServiceMock.Verify(
            s => s.CancelSubscription(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}

/// <summary>
/// DbContext de test minimal pour Abonnements + LiensSystempayAbonnements.
/// </summary>
internal class AbonnementsTestDbContext : DbContext
{
    public AbonnementsTestDbContext(DbContextOptions<AbonnementsTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<AbonnementEntity> Abonnements { get; set; } = null!;
    public DbSet<LienSystempayAbonnementEntity> LiensSystempayAbonnements { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // EF a besoin d'une clé pour chaque entity
        modelBuilder.Entity<AbonnementEntity>().HasKey(e => e.Id);

        // Si l'entity n'a pas d'Id, on force une clé composite sur ModuleId + SystempayId
        modelBuilder.Entity<LienSystempayAbonnementEntity>()
            .HasKey(e => new { e.ModuleId, e.SystempayId });

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
