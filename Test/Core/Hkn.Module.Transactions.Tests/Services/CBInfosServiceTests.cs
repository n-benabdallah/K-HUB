using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Module.Transactions.Tests.Services
{
    [TestFixture]
    public class CBInfosServiceTests
    {
        private IMapper _mapper = null!;
        private CBInfosService _service = null!;
        private CBInfosTestDbContext _dbContext = null!;
        private Mock<IHokenDbContext> _contextMock = null!;
        private Mock<ISystempayService> _systempayServiceMock = null!;
        private Mock<ILogger<CBInfosService>> _loggerMock = null!;

        [SetUp]
        public void SetUp()
        {
            // DbContext EF InMemory pour simuler IHokenDbContext.CBInfos
            var options = new DbContextOptionsBuilder<CBInfosTestDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new CBInfosTestDbContext(options);

            _contextMock = new Mock<IHokenDbContext>();

            _contextMock
                .Setup(c => c.CBInfos)
                .Returns(_dbContext.CBInfos);

            _contextMock
                .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .Returns((CancellationToken ct) => _dbContext.SaveChangesAsync(ct));

            // AutoMapper : chargement du TransactionProfile du module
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

            _loggerMock = new Mock<ILogger<CBInfosService>>();
            _systempayServiceMock = new Mock<ISystempayService>();

            _service = new CBInfosService(
                _loggerMock.Object,
                _contextMock.Object,
                _mapper,
                _systempayServiceMock.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext?.Dispose();
        }

        #region CreateCBInfosAsync

        [Test]
        public void CreateCBInfosAsync_Should_Throw_When_CBInfos_Is_Null()
        {
            // Arrange
            CBInfos? cbInfos = null;

            // Act
            var act = () => _service.CreateCBInfosAsync(cbInfos!, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentNullException>());
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la création du CBInfos."));
        }

        [Test]
        public async Task CreateCBInfosAsync_Should_Map_And_Add_CBInfos()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var cbInfos = new CBInfos
            {
                Id = Guid.NewGuid(),
                Alias = "alias-1234",
                Pan = "****1234",
                EstActif = true,
                DebutDate = now,
                FinDate = now.AddYears(1)
            };

            // Act
            var result = await _service.CreateCBInfosAsync(cbInfos, CancellationToken.None);
            await _dbContext.SaveChangesAsync(); // commit pour les requêtes EF

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Alias, Is.EqualTo("alias-1234"));

            var entityInDb = await _dbContext.CBInfos.SingleAsync();
            Assert.That(entityInDb.Alias, Is.EqualTo("alias-1234"));
            Assert.That(entityInDb.Pan, Is.EqualTo("****1234"));
            Assert.That(entityInDb.EstActif, Is.True);
        }

        #endregion

        #region GetCBInfosByIdAsync

        [Test]
        public void GetCBInfosByIdAsync_Should_Throw_When_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var act = () => _service.GetCBInfosByIdAsync(id, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ces infos cb n'existent pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération des infos cb par son Id."));
        }

        [Test]
        public async Task GetCBInfosByIdAsync_Should_Return_CBInfos_When_Found()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new CBInfosEntity
            {
                Id = id,
                Alias = "alias-5678",
                Pan = "****5678",
                EstActif = true,
                DebutDate = now,
                FinDate = now.AddYears(2)
            };

            _dbContext.CBInfos.Add(entity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetCBInfosByIdAsync(id, CancellationToken.None);

            // Assert
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Alias, Is.EqualTo("alias-5678"));
            Assert.That(result.Pan, Is.EqualTo("****5678"));
        }

        #endregion

        #region GetCBInfosByTransactionIdAsync

        [Test]
        public void GetCBInfosByTransactionIdAsync_Should_Throw_When_Alias_Is_Null()
        {
            // Arrange
            var transactionId = Guid.NewGuid();

            _systempayServiceMock
                .Setup(s => s.GetAliasByTransactionId(transactionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((string?)null);

            // Act
            var act = () => _service.GetCBInfosByTransactionIdAsync(transactionId, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Auncun alias ne correspond à cette transaction."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération des infos cb par l'id d'une transaction."));
        }

        [Test]
        public void GetCBInfosByTransactionIdAsync_Should_Throw_When_CBInfos_Not_Found_For_Alias()
        {
            // Arrange
            var transactionId = Guid.NewGuid();
            var alias = "alias-missing";

            _systempayServiceMock
                .Setup(s => s.GetAliasByTransactionId(transactionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(alias);

            _systempayServiceMock
                .Setup(s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()))
                .ReturnsAsync((CBInfos)null!);

            // Act
            var act = () => _service.GetCBInfosByTransactionIdAsync(transactionId, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Aucunes infos cb ne correspondent à cet alias."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération des infos cb par l'id d'une transaction."));
        }

        [Test]
        public async Task GetCBInfosByTransactionIdAsync_Should_Return_CBInfos_When_Found()
        {
            // Arrange
            var transactionId = Guid.NewGuid();
            var alias = "alias-ok";

            var cbInfos = new CBInfos
            {
                Id = Guid.NewGuid(),
                Alias = alias,
                Pan = "****9999",
                EstActif = true,
                DebutDate = DateTimeOffset.UtcNow,
                FinDate = DateTimeOffset.UtcNow.AddYears(1)
            };

            _systempayServiceMock
                .Setup(s => s.GetAliasByTransactionId(transactionId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(alias);

            _systempayServiceMock
                .Setup(s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()))
                .ReturnsAsync(cbInfos);

            // Act
            var result = await _service.GetCBInfosByTransactionIdAsync(transactionId, CancellationToken.None);

            // Assert
            Assert.That(result, Is.SameAs(cbInfos));

            _systempayServiceMock.Verify(
                s => s.GetAliasByTransactionId(transactionId, It.IsAny<CancellationToken>()),
                Times.Once);

            _systempayServiceMock.Verify(
                s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #endregion

        #region UpdateCBInfos

        [Test]
        public void UpdateCBInfos_Should_Throw_When_Entity_Not_Found()
        {
            // Arrange
            var cbInfos = new CBInfos
            {
                Id = Guid.NewGuid(),
                Alias = "alias-update",
                Pan = "****1111",
                EstActif = true,
                DebutDate = DateTimeOffset.UtcNow,
                FinDate = DateTimeOffset.UtcNow.AddYears(1)
            };

            // Act
            var act = () => _service.UpdateCBInfos(cbInfos, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException!.Message, Is.EqualTo("Ces infos cb n'existent pas."));
            Assert.That(ex.Message, Is.EqualTo("Erreur lors du mise à jour des infos cb."));
        }

        [Test]
        public async Task UpdateCBInfos_Should_Update_Entity_When_Found()
        {
            // Arrange
            var id = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;

            var entity = new CBInfosEntity
            {
                Id = id,
                Alias = "old-alias",
                Pan = "****0000",
                EstActif = true,
                DebutDate = now.AddYears(-1),
                FinDate = now
            };

            _dbContext.CBInfos.Add(entity);
            await _dbContext.SaveChangesAsync();

            var updated = new CBInfos
            {
                Id = id,
                Alias = "new-alias",
                Pan = "****1234",
                EstActif = false,
                DebutDate = now.AddMonths(-6),
                FinDate = now.AddYears(1)
            };

            // Act
            var result = await _service.UpdateCBInfos(updated, CancellationToken.None);
            await _dbContext.SaveChangesAsync();

            // Assert
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Alias, Is.EqualTo("new-alias"));
            Assert.That(result.Pan, Is.EqualTo("****1234"));
            Assert.That(result.EstActif, Is.False);

            var entityInDb = await _dbContext.CBInfos.SingleAsync();
            Assert.That(entityInDb.Alias, Is.EqualTo("new-alias"));
            Assert.That(entityInDb.Pan, Is.EqualTo("****1234"));
            Assert.That(entityInDb.EstActif, Is.False);
        }

        #endregion

        #region GetCBInfosAsync

        [Test]
        public async Task GetCBInfosAsync_Should_Return_CBInfos_From_Systempay()
        {
            // Arrange
            var alias = "alias-systempay";

            var cbInfos = new CBInfos
            {
                Id = Guid.NewGuid(),
                Alias = alias,
                Pan = "****2222",
                EstActif = true,
                DebutDate = DateTimeOffset.UtcNow,
                FinDate = DateTimeOffset.UtcNow.AddYears(1)
            };

            _systempayServiceMock
                .Setup(s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()))
                .ReturnsAsync(cbInfos);

            // Act
            var result = await _service.GetCBInfosAsync(alias, CancellationToken.None);

            // Assert
            Assert.That(result, Is.SameAs(cbInfos));

            _systempayServiceMock.Verify(
                s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Test]
        public void GetCBInfosAsync_Should_Wrap_Exception_From_Systempay()
        {
            // Arrange
            var alias = "alias-error";

            _systempayServiceMock
                .Setup(s => s.GetCBInfosByAlias(alias, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("systempay error"));

            // Act
            var act = () => _service.GetCBInfosAsync(alias, CancellationToken.None);

            // Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await act());
            Assert.That(ex!.InnerException, Is.TypeOf<InvalidOperationException>());
            Assert.That(ex.Message, Is.EqualTo("Erreur lors de la récupération des CB infos dans systempay."));
        }

        #endregion
    }

    /// <summary>
    /// DbContext de test minimal pour CBInfos.
    /// </summary>
    internal class CBInfosTestDbContext : DbContext
    {
        public CBInfosTestDbContext(DbContextOptions<CBInfosTestDbContext> options)
            : base(options)
        {
        }

        public DbSet<CBInfosEntity> CBInfos { get; set; } = null!;

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => base.SaveChangesAsync(cancellationToken);
    }
}
