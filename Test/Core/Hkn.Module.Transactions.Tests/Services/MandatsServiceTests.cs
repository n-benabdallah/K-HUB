using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Mandats.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Mandats.Tests.Services
{
    [TestFixture]
    public class MandatsServiceTests
    {
        private IMapper _mapper = null!;
        private MandatsService _service = null!;
        private MandatsTestDbContext _dbContext = null!;
        private Mock<IHokenDbContext> _contextMock = null!;
        private Mock<ILogger<MandatsService>> _loggerMock = null!;

        [SetUp]
        public void SetUp()
        {
            // DbContext InMemory
            var options = new DbContextOptionsBuilder<MandatsTestDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new MandatsTestDbContext(options);

            _contextMock = new Mock<IHokenDbContext>();

            _contextMock
                .Setup(c => c.Mandats)
                .Returns(_dbContext.Mandats);

            _contextMock
                .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

            // AutoMapper : on réutilise le TransactionProfile déjà utilisé ailleurs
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

            _loggerMock = new Mock<ILogger<MandatsService>>();

            _service = new MandatsService(
                _loggerMock.Object,
                _contextMock.Object,
                _mapper);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext?.Dispose();
        }

        #region CreateMandatAsync

        [Test]
        public void CreateMandatAsync_Should_Throw_When_Mandat_Is_Null()
        {
            // Arrange
            Mandat? mandat = null;

            // Act
            var act = () => _service.CreateMandatAsync(mandat!, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
            Assert.That(ex.Message, Is.EqualTo("Erreur lors du création du mandat."));
        }

        [Test]
        public async Task CreateMandatAsync_Should_Map_And_Add_Mandat()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;

            var mandat = new Mandat
            {
                Id = Guid.NewGuid(),
                RumId = "RUM-TEST-001",
                ICS = "FR12ZZZ123456",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddMonths(12),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            // Act
            var result = await _service.CreateMandatAsync(mandat, CancellationToken.None);
            await _dbContext.SaveChangesAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.RumId, Is.EqualTo("RUM-TEST-001"));
            Assert.That(result.ICS, Is.EqualTo("FR12ZZZ123456"));

            var entityInDb = await _dbContext.Mandats.SingleAsync();
            Assert.That(entityInDb.RumId, Is.EqualTo("RUM-TEST-001"));
            Assert.That(entityInDb.ICS, Is.EqualTo("FR12ZZZ123456"));
            Assert.That(entityInDb.EstActif, Is.True);
            Assert.That(entityInDb.EstSupprime, Is.False);
        }

        #endregion

        #region SoftDeleteMandatAsync

        [Test]
        public void SoftDeleteMandatAsync_Should_Throw_When_Mandat_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _service.SoftDeleteMandatAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat n'existe pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression du mandat."));
        }

        [Test]
        public async Task SoftDeleteMandatAsync_Should_Throw_When_Already_SoftDeleted()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-DEL-001",
                ICS = "FR12ZZZDEL",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = true,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var act = () => _service.SoftDeleteMandatAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat a déjà été supprimé."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression du mandat."));
        }

        [Test]
        public async Task SoftDeleteMandatAsync_Should_Remove_Entity_And_Return_Mandat()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-DEL-002",
                ICS = "FR12ZZZDEL2",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.SoftDeleteMandatAsync(id, CancellationToken.None);

            // Assert
            Assert.That(result.RumId, Is.EqualTo("RUM-DEL-002"));

            var entry = _dbContext.Entry(entity);
            Assert.That(entry.State, Is.EqualTo(EntityState.Deleted));
        }

        #endregion

        #region GetMandatByIdAsync

        [Test]
        public void GetMandatByIdAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _service.GetMandatByIdAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat n'existe pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du mandat par son Id."));
        }

        [Test]
        public async Task GetMandatByIdAsync_Should_Return_Mandat_When_Found()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-GET-001",
                ICS = "FR12ZZZGET",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetMandatByIdAsync(id, CancellationToken.None);

            // Assert
            Assert.That(result.RumId, Is.EqualTo("RUM-GET-001"));
            Assert.That(result.ICS, Is.EqualTo("FR12ZZZGET"));
            Assert.That(result.EstActif, Is.True);
            Assert.That(result.EstSupprime, Is.False);
        }

        #endregion

        #region UpdateMandatAsync

        [Test]
        public void UpdateMandatAsync_Should_Throw_When_Mandat_Not_Found()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;

            var mandat = new Mandat
            {
                Id = Guid.NewGuid(),
                RumId = "RUM-UPD-001",
                ICS = "FR12ZZZUPD",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            // Act
            var act = () => _service.UpdateMandatAsync(mandat, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat n'existe pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour du mandat."));
        }

        [Test]
        public async Task UpdateMandatAsync_Should_Throw_When_Mandat_SoftDeleted()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-UPD-DEL",
                ICS = "FR12ZZZUPDDEL",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = true,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            var mandat = new Mandat
            {
                Id = id,
                RumId = "RUM-UPD-DEL",
                ICS = "FR12ZZZUPDDEL",
                DossierId = entity.DossierId,
                ClientRibId = entity.ClientRibId,
                HokenRibId = entity.HokenRibId,
                DebutDate = entity.DebutDate,
                FinDate = entity.FinDate,
                DernierPrelevementDate = entity.DernierPrelevementDate,
                EstSupprime = false,
                EstActif = true,
                CreationDate = entity.CreationDate
            };

            // Act
            var act = () => _service.UpdateMandatAsync(mandat, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat a été supprimé."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour du mandat."));
        }

        [Test]
        public async Task UpdateMandatAsync_Should_Throw_When_Mandat_Inactif()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-UPD-INACTIF",
                ICS = "FR12ZZZUPDINACT",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = false,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            var mandat = new Mandat
            {
                Id = id,
                RumId = "RUM-UPD-INACTIF",
                ICS = "FR12ZZZUPDINACT",
                DossierId = entity.DossierId,
                ClientRibId = entity.ClientRibId,
                HokenRibId = entity.HokenRibId,
                DebutDate = entity.DebutDate,
                FinDate = entity.FinDate,
                DernierPrelevementDate = entity.DernierPrelevementDate,
                EstSupprime = false,
                EstActif = false,
                CreationDate = entity.CreationDate
            };

            // Act
            var act = () => _service.UpdateMandatAsync(mandat, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat n'est pas actif."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la mise à jour du mandat."));
        }

        [Test]
        public async Task UpdateMandatAsync_Should_Update_When_Valid()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-OLD",
                ICS = "FR12ZZZOLD",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            var mandat = new Mandat
            {
                Id = id,
                RumId = "RUM-NEW",
                ICS = "FR12ZZZNEW",
                DossierId = entity.DossierId,
                ClientRibId = entity.ClientRibId,
                HokenRibId = entity.HokenRibId,
                DebutDate = entity.DebutDate,
                FinDate = entity.FinDate,
                DernierPrelevementDate = entity.DernierPrelevementDate,
                EstSupprime = false,
                EstActif = true,
                CreationDate = entity.CreationDate
            };

            // Act
            var result = await _service.UpdateMandatAsync(mandat, CancellationToken.None);
            await _dbContext.SaveChangesAsync();

            // Assert
            Assert.That(result.RumId, Is.EqualTo("RUM-NEW"));
            Assert.That(result.ICS, Is.EqualTo("FR12ZZZNEW"));

            var entityInDb = await _dbContext.Mandats.SingleAsync();
            Assert.That(entityInDb.RumId, Is.EqualTo("RUM-NEW"));
            Assert.That(entityInDb.ICS, Is.EqualTo("FR12ZZZNEW"));
        }

        #endregion

        #region FilterMandatsAsync

        [Test]
        public async Task FilterMandatsAsync_Should_Filter_By_All_Criteria()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var dossierId = Guid.NewGuid();
            var clientRibId = Guid.NewGuid();
            var hokenRibId = Guid.NewGuid();

            var mandatMatch = new MandatEntity
            {
                Id = Guid.NewGuid(),
                RumId = "RUM-FILTRE-OK",
                ICS = "FR12ZZZFILTRE",
                DossierId = dossierId,
                ClientRibId = clientRibId,
                HokenRibId = hokenRibId,
                DebutDate = now.AddDays(-10),
                FinDate = now.AddDays(10),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now.Date
            };

            var mandatOther = new MandatEntity
            {
                Id = Guid.NewGuid(),
                RumId = "RUM-FILTRE-NO",
                ICS = "FR12ZZZOTHER",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.AddDays(-30),
                FinDate = now.AddDays(30),
                DernierPrelevementDate = now.AddDays(-1),
                EstSupprime = true,
                EstActif = false,
                CreationDate = now.AddDays(-5)
            };

            _dbContext.Mandats.AddRange(mandatMatch, mandatOther);
            await _dbContext.SaveChangesAsync();

            var filtre = new MandatFiltre
            {
                InclureSupprime = false,
                InclureNonActif = false,
                FirstPrelevement = true, // DernierPrelevementDate null
                ICS = "FR12ZZZFILTRE",
                RumId = "RUM-FILTRE-OK",
                DossierId = dossierId,
                ClientRibId = clientRibId,
                HokenRibId = hokenRibId,
                DebutDernierPrelevementDate = null,
                FinDernierPrelevementDate = null,
                DebutDate = now.AddDays(-20),
                FinDate = now.AddDays(20),
                CreationDate = mandatMatch.CreationDate
            };

            // Act
            var result = await _service.FilterMandatsAsync(filtre, CancellationToken.None);

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].RumId, Is.EqualTo("RUM-FILTRE-OK"));
            Assert.That(result[0].ICS, Is.EqualTo("FR12ZZZFILTRE"));
        }

        #endregion

        #region DeactivateMandatAsync

        [Test]
        public void DeactivateMandatAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _service.DeactivateMandatAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat n'existe pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la désactivation du mandat."));
        }

        [Test]
        public async Task DeactivateMandatAsync_Should_Throw_When_SoftDeleted()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-DESACT-DEL",
                ICS = "FR12ZZZDESDEL",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = true,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var act = () => _service.DeactivateMandatAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat a été supprimé."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la désactivation du mandat."));
        }

        [Test]
        public async Task DeactivateMandatAsync_Should_Throw_When_Already_Inactive()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-DESACT-ALREADY",
                ICS = "FR12ZZZDESALR",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = now.AddYears(1),
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = false,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var act = () => _service.DeactivateMandatAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce mandat a déjà été désactivé."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la désactivation du mandat."));
        }

        [Test]
        public async Task DeactivateMandatAsync_Should_Set_EstActif_False_And_Set_FinDate()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new MandatEntity
            {
                Id = id,
                RumId = "RUM-DESACT-OK",
                ICS = "FR12ZZZDESOK",
                DossierId = Guid.NewGuid(),
                ClientRibId = Guid.NewGuid(),
                HokenRibId = Guid.NewGuid(),
                DebutDate = now.Date,
                FinDate = null,
                DernierPrelevementDate = null,
                EstSupprime = false,
                EstActif = true,
                CreationDate = now
            };

            _dbContext.Mandats.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.DeactivateMandatAsync(id, CancellationToken.None);
            await _dbContext.SaveChangesAsync();

            // Assert
            Assert.That(result.EstActif, Is.False);
            Assert.That(result.FinDate, Is.Not.Null);

            var entityInDb = await _dbContext.Mandats.SingleAsync();
            Assert.That(entityInDb.EstActif, Is.False);
            Assert.That(entityInDb.FinDate.HasValue, Is.True);
        }

        #endregion
    }

    internal class MandatsTestDbContext : DbContext
    {
        public MandatsTestDbContext(DbContextOptions<MandatsTestDbContext> options)
            : base(options)
        {
        }

        public DbSet<MandatEntity> Mandats { get; set; } = null!;

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => base.SaveChangesAsync(cancellationToken);
    }
}
