using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Models;
using Hkn.Module.Transactions.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Transactions.Tests.Services
{
    [TestFixture]
    public class LiensSystempayAbonnementsServiceTests
    {
        private IMapper _mapper = null!;
        private LiensSystempayAbonnementsService _service = null!;
        private LiensSystempayAbonnementsTestDbContext _dbContext = null!;
        private Mock<IHokenDbContext> _contextMock = null!;
        private Mock<ILogger<LiensSystempayAbonnementsService>> _loggerMock = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<LiensSystempayAbonnementsTestDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new LiensSystempayAbonnementsTestDbContext(options);

            _contextMock = new Mock<IHokenDbContext>();

            _contextMock
                .Setup(c => c.LiensSystempayAbonnements)
                .Returns(_dbContext.LiensSystempayAbonnements);

            _contextMock
                .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

            // AutoMapper : TransactionProfile du module Transactions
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

            _loggerMock = new Mock<ILogger<LiensSystempayAbonnementsService>>();

            _service = new LiensSystempayAbonnementsService(
                _loggerMock.Object,
                _contextMock.Object,
                _mapper);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext?.Dispose();
        }

        #region CreateLienSystempayAbonnementAsync

        [Test]
        public void CreateLienSystempayAbonnementAsync_Should_Throw_When_Lien_Is_Null()
        {
            // Arrange
            LienSystempayAbonnement? lien = null;

            // Act
            var act = () => _service.CreateLienSystempayAbonnementAsync(lien!, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création du lien entre Systempay et l'abonnement."));
            Assert.That(ex.InnerException, Is.Not.Null);
        }

        [Test]
        public async Task CreateLienSystempayAbonnementAsync_Should_Map_And_Add_Lien()
        {
            // Arrange
            var moduleId = Guid.NewGuid();
            var systempayId = "SYS-ABO-001";

            var lien = new LienSystempayAbonnement
            {
                ModuleId = moduleId,
                SystempayId = systempayId,
                Alias = "alias-create",
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow,
                ModificationDate = DateTimeOffset.UtcNow
            };

            // Act
            var result = await _service.CreateLienSystempayAbonnementAsync(lien, CancellationToken.None);
            await _dbContext.SaveChangesAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ModuleId, Is.EqualTo(moduleId));
            Assert.That(result.SystempayId, Is.EqualTo(systempayId));
            Assert.That(result.Alias, Is.EqualTo("alias-create"));

            var entityInDb = await _dbContext.LiensSystempayAbonnements.SingleAsync();
            Assert.That(entityInDb.ModuleId, Is.EqualTo(moduleId));
            Assert.That(entityInDb.SystempayId, Is.EqualTo(systempayId));
            Assert.That(entityInDb.Alias, Is.EqualTo("alias-create"));
            Assert.That(entityInDb.EstSupprime, Is.False);
        }

        #endregion

        #region GetLienByAbonnementIdAsync

        [Test]
        public void GetLienByAbonnementIdAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _service.GetLienByAbonnementIdAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lien n'existe pas"));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du lien par son Id d'Abonnement"));
        }

        [Test]
        public async Task GetLienByAbonnementIdAsync_Should_Return_Lien_When_Found()
        {
            // Arrange
            var moduleId = Guid.NewGuid();
            var entity = new LienSystempayAbonnementEntity
            {
                ModuleId = moduleId,
                SystempayId = "SYS-ABO-GET",
                Alias = "alias-get-abonnement",
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow,
                ModificationDate = DateTimeOffset.UtcNow
            };

            _dbContext.LiensSystempayAbonnements.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetLienByAbonnementIdAsync(moduleId, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ModuleId, Is.EqualTo(moduleId));
            Assert.That(result.SystempayId, Is.EqualTo("SYS-ABO-GET"));
            Assert.That(result.Alias, Is.EqualTo("alias-get-abonnement"));
        }

        #endregion

        #region GetLienBySystempayIdAsync

        [Test]
        public void GetLienBySystempayIdAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var systempayId = "SYS-UNKNOWN";

            // Act
            var act = () => _service.GetLienBySystempayIdAsync(systempayId, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lien n'existe pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération du lien par son Id de Systempay"));
        }

        [Test]
        public async Task GetLienBySystempayIdAsync_Should_Return_Lien_When_Found()
        {
            // Arrange
            var moduleId = Guid.NewGuid();
            var systempayId = "SYS-ABO-GET2";

            var entity = new LienSystempayAbonnementEntity
            {
                ModuleId = moduleId,
                SystempayId = systempayId,
                Alias = "alias-get-systempay",
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow,
                ModificationDate = DateTimeOffset.UtcNow
            };

            _dbContext.LiensSystempayAbonnements.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetLienBySystempayIdAsync(systempayId, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ModuleId, Is.EqualTo(moduleId));
            Assert.That(result.SystempayId, Is.EqualTo(systempayId));
            Assert.That(result.Alias, Is.EqualTo("alias-get-systempay"));
        }

        #endregion

        #region DeleteLienSystempayAbonnementAsync

        [Test]
        public void DeleteLienSystempayAbonnementAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var moduleId = Guid.NewGuid();
            var systempayId = "SYS-NOT-EXIST";

            // Act
            var act = () => _service.DeleteLienSystempayAbonnementAsync(moduleId, systempayId, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ce lien n'existe pas"));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la suppression logique du lien abonnement-systempay"));
        }

        [Test]
        public async Task DeleteLienSystempayAbonnementAsync_Should_Remove_Entity_And_Return_Lien()
        {
            // Arrange
            var moduleId = Guid.NewGuid();
            var systempayId = "SYS-ABO-DEL";

            var entity = new LienSystempayAbonnementEntity
            {
                ModuleId = moduleId,
                SystempayId = systempayId,
                Alias = "alias-del",
                EstSupprime = false,
                CreationDate = DateTimeOffset.UtcNow,
                ModificationDate = DateTimeOffset.UtcNow
            };

            _dbContext.LiensSystempayAbonnements.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.DeleteLienSystempayAbonnementAsync(moduleId, systempayId, CancellationToken.None);

            // Assert
            Assert.That(result.ModuleId, Is.EqualTo(moduleId));
            Assert.That(result.SystempayId, Is.EqualTo(systempayId));
            Assert.That(result.Alias, Is.EqualTo("alias-del"));

            var entry = _dbContext.Entry(entity);
            Assert.That(entry.State, Is.EqualTo(EntityState.Deleted));
        }

        #endregion
    }

    internal class LiensSystempayAbonnementsTestDbContext : DbContext
    {
        public LiensSystempayAbonnementsTestDbContext(DbContextOptions<LiensSystempayAbonnementsTestDbContext> options)
            : base(options)
        {
        }

        public DbSet<LienSystempayAbonnementEntity> LiensSystempayAbonnements { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clé primaire composite
            modelBuilder.Entity<LienSystempayAbonnementEntity>()
                .HasKey(e => new { e.ModuleId, e.SystempayId });
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => base.SaveChangesAsync(cancellationToken);
    }
}
