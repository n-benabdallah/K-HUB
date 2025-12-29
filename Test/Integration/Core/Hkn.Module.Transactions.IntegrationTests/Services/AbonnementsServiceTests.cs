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
public class AbonnementsServiceTests
{
    private IMapper _mapper = null!;
    private AbonnementsService _service = null!;
    private AbonnementsTestDbContext _dbContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    private Mock<ISystempayService> _systempayServiceMock = null!;
    private Mock<ICBInfosService> _cbInfosServiceMock = null!;
    private Mock<ILogger<AbonnementsService>> _loggerMock = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AbonnementsTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AbonnementsTestDbContext(options);
        _dbContext.Database.EnsureCreated();
        _dbContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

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
        _connection?.Dispose();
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
            CBInfosId = null, // ✅ évite FK SQLite si CBInfos est une FK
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

        // Assert sur la BDD SQLite
        var entityInDb = await _dbContext.Abonnements.SingleAsync();
        Assert.That(entityInDb.MontantInitial, Is.EqualTo(100000));
        Assert.That(entityInDb.Frequence, Is.EqualTo(AbonnementFrequenceEnum.Mensuel));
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

        var entity = new AbonnementEntity
        {
            Id = id,
            MontantInitial = 100000,
            MontantRecurrent = 200000,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 5,
            CBInfosId = null, // ✅ évite FK SQLite si CBInfos est une FK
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
        Assert.That(result.CBInfosId, Is.Null);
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

        // --- Seed "parents" potentiels pour éviter FK SQLite ---
        // (1) Abonnement principal attendu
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

        // (2) Fallback si jamais le lien est inséré avec une FK Guid.Empty (mapping/props non renseignées)
        //     (ça évite un FK fail "bête" sur Guid.Empty)
        var fallbackEntity = new AbonnementEntity
        {
            Id = Guid.Empty,
            MontantInitial = 1,
            MontantRecurrent = 1,
            DebutDate = now.Date,
            FinDate = now.Date.AddYears(1),
            Frequence = AbonnementFrequenceEnum.Mensuel,
            PrelevementJour = 1,
            CBInfosId = cbInfosId,
            EstActif = true
        };

        // (3) Seed CBInfosEntity si ce type est bien dans le modèle EF (via navigation/conventions)
        void SeedIfInModel(Type clrType, Action<object> init)
        {
            if (_dbContext.Model.FindEntityType(clrType) == null)
                return;

            object obj = Activator.CreateInstance(clrType)!;

            void Set(string propName, object? value)
            {
                var p = clrType.GetProperty(propName);
                if (p == null || !p.CanWrite) return;

                if (value == null)
                {
                    if (!p.PropertyType.IsValueType || Nullable.GetUnderlyingType(p.PropertyType) != null)
                        p.SetValue(obj, null);
                    return;
                }

                var target = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

                // conversions DateTime / DateTimeOffset selon le type de la prop
                if (target == typeof(DateTime) && value is DateTimeOffset dto) value = dto.DateTime;
                if (target == typeof(DateTimeOffset) && value is DateTime dt) value = new DateTimeOffset(dt);

                if (target.IsAssignableFrom(value.GetType()))
                {
                    p.SetValue(obj, value);
                    return;
                }

                // conversions simples (int/bool/etc.)
                if (target == typeof(Guid) && value is Guid g)
                {
                    p.SetValue(obj, g);
                    return;
                }

                p.SetValue(obj, Convert.ChangeType(value, target));
            }

            init(obj);
            _dbContext.Add(obj);
        }

        // On tente de seed CBInfosEntity avec des champs "classiques" (si présents)
        SeedIfInModel(typeof(CBInfosEntity), cb =>
        {
            // clés
            typeof(CBInfosEntity).GetProperty("Id")?.SetValue(cb, cbInfosId);

            // champs fréquents (si présents dans l'entity)
            typeof(CBInfosEntity).GetProperty("Alias")?.SetValue(cb, "ALIAS-001");
            typeof(CBInfosEntity).GetProperty("Pan")?.SetValue(cb, "XXXX");
            typeof(CBInfosEntity).GetProperty("EstActif")?.SetValue(cb, true);

            // dates fréquentes (si présentes)
            // on pose les deux formats pour couvrir DateTime et DateTimeOffset
            var debutProp = typeof(CBInfosEntity).GetProperty("DebutDate");
            if (debutProp != null)
            {
                if (debutProp.PropertyType == typeof(DateTime)) debutProp.SetValue(cb, now.Date);
                else if (debutProp.PropertyType == typeof(DateTimeOffset)) debutProp.SetValue(cb, now);
            }

            var finProp = typeof(CBInfosEntity).GetProperty("FinDate");
            if (finProp != null)
            {
                if (finProp.PropertyType == typeof(DateTime)) finProp.SetValue(cb, now.Date.AddYears(3));
                else if (finProp.PropertyType == typeof(DateTimeOffset)) finProp.SetValue(cb, now.AddYears(3));
            }

            typeof(CBInfosEntity).GetProperty("EstSupprime")?.SetValue(cb, false);

            var creationProp = typeof(CBInfosEntity).GetProperty("CreationDate");
            if (creationProp != null)
            {
                if (creationProp.PropertyType == typeof(DateTimeOffset)) creationProp.SetValue(cb, now);
                else if (creationProp.PropertyType == typeof(DateTime)) creationProp.SetValue(cb, now.DateTime);
            }

            var modifProp = typeof(CBInfosEntity).GetProperty("ModificationDate");
            if (modifProp != null)
            {
                if (modifProp.PropertyType == typeof(DateTimeOffset)) modifProp.SetValue(cb, now);
                else if (modifProp.PropertyType == typeof(DateTime)) modifProp.SetValue(cb, now.DateTime);
            }
        });

        _dbContext.Abonnements.AddRange(entity, fallbackEntity);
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

        // ✅ commit virtuel
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.That(result.MontantInitial, Is.EqualTo(150000));
        Assert.That(result.MontantRecurrent, Is.EqualTo(250000));

        var lienInDb = await _dbContext.LiensSystempayAbonnements.SingleAsync();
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
    public void CancelAbonnementAsync_Should_Throw_When_Not_Found()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var act = () => _service.CancelAbonnementAsync(unknownId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de l'annulation de l'abonnement"));
        Assert.That(ex.InnerException, Is.Not.Null);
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
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de l'annulation de l'abonnement"));
        Assert.That(ex.InnerException, Is.Not.Null);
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

    private async Task DumpSqliteForeignKeyInfoAsync()
    {
        var conn = _dbContext.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();

        // Liste des violations FK
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_key_check;";
            using var reader = await cmd.ExecuteReaderAsync();

            Console.WriteLine("=== PRAGMA foreign_key_check ===");
            while (await reader.ReadAsync())
            {
                // colonnes: table, rowid, parent, fkid
                Console.WriteLine(
                    $"table={reader.GetString(0)}, rowid={reader.GetInt64(1)}, parent={reader.GetString(2)}, fkid={reader.GetInt64(3)}");
            }
        }

        // Liste des FKs de la table Abonnements (nom exact depuis EF)
        var abonnementEntityType = _dbContext.Model.GetEntityTypes()
            .FirstOrDefault(t => t.ClrType.Name.Contains("Abonnement"));

        if (abonnementEntityType?.GetTableName() is string tableName)
        {
            using var cmd2 = conn.CreateCommand();
            cmd2.CommandText = $"PRAGMA foreign_key_list('{tableName}');";
            using var reader2 = await cmd2.ExecuteReaderAsync();

            Console.WriteLine($"=== PRAGMA foreign_key_list('{tableName}') ===");
            while (await reader2.ReadAsync())
            {
                // colonnes standard: id, seq, table, from, to, on_update, on_delete, match
                Console.WriteLine(
                    $"ref_table={reader2.GetString(2)}, from={reader2.GetString(3)}, to={reader2.GetString(4)}, on_delete={reader2.GetString(6)}");
            }
        }
    }
}

/// <summary>
/// DbContext de test minimal pour Abonnements + LiensSystempayAbonnements.
/// </summary>
internal class AbonnementsTestDbContext : SqliteTestDbContextBase
{
    public AbonnementsTestDbContext(DbContextOptions<AbonnementsTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<AbonnementEntity> Abonnements { get; set; } = null!;
    public DbSet<LienSystempayAbonnementEntity> LiensSystempayAbonnements { get; set; } = null!;

    protected override void OnModelCreatingCore(ModelBuilder modelBuilder)
    {
        // EF a besoin d'une clé pour chaque entity
        modelBuilder.Entity<AbonnementEntity>().HasKey(e => e.Id);

        // Si l'entity n'a pas d'Id, on force une clé composite sur ModuleId + SystempayId
        modelBuilder.Entity<LienSystempayAbonnementEntity>()
            .HasKey(e => new { e.ModuleId, e.SystempayId });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
