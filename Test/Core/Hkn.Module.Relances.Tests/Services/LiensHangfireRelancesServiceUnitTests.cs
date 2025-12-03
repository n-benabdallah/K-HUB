using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Module.Relances.Models;
using Hkn.Module.Relances.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Module.Relances.Tests.Services;

[TestFixture]
public class LiensHangfireRelancesServiceUnitTests
{
    private Mock<ILogger<LiensHangfireRelancesService>> _loggerMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<DbSet<LienHangfireRelanceEntity>> _liensDbSetMock = null!;

    private LiensHangfireRelancesService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _loggerMock = new Mock<ILogger<LiensHangfireRelancesService>>();
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        _liensDbSetMock = new Mock<DbSet<LienHangfireRelanceEntity>>();

        _dbContextMock
            .Setup(c => c.LiensHangfireRelances)
            .Returns(_liensDbSetMock.Object);

        _service = new LiensHangfireRelancesService(
            _loggerMock.Object,
            _dbContextMock.Object,
            _mapperMock.Object);
    }

    #region CreateLienHangfireRelanceAsync

    [Test]
    public async Task CreateLienHangfireRelanceAsync_Should_Map_And_Add_And_Return_Created_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-123";

        var lienModel = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = DateTime.UtcNow
        };

        var entity = new LienHangfireRelanceEntity
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = lienModel.DateExecution
        };

        var returnedModel = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = lienModel.DateExecution
        };

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(lienModel))
            .Returns(entity);

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelance>(entity))
            .Returns(returnedModel);

        // Act
        var result = await _service.CreateLienHangfireRelanceAsync(lienModel, CancellationToken.None);

        // Assert
        result.Should().Be(returnedModel);

        _liensDbSetMock.Verify(
            s => s.AddAsync(entity, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateLienHangfireRelanceAsync_Should_Throw_Generic_Exception_When_Mapper_Fails()
    {
        // Arrange
        var lienModel = new LienHangfireRelance
        {
            ModuleId = Guid.NewGuid(),
            HangfireId = "job-err",
            DateExecution = DateTime.UtcNow
        };

        _mapperMock
            .Setup(m => m.Map<LienHangfireRelanceEntity>(lienModel))
            .Throws(new InvalidOperationException("Mapping error"));

        // Act
        Func<Task> act = async () => await _service.CreateLienHangfireRelanceAsync(lienModel, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la création du lien entre Hangfire et la relance.");
        ex.Which.InnerException.Should().BeOfType<InvalidOperationException>();
    }

    #endregion

    #region RecupererDernierHangfireIdAsync

    [Test]
    public void RecupererDernierHangfireIdAsync_Should_Return_Max_HangfireId_For_Module()
    {
        // Arrange
        var moduleId1 = Guid.NewGuid();
        var moduleId2 = Guid.NewGuid();

        var data = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow.AddHours(-2)
            },
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-003",
                DateExecution = DateTime.UtcNow.AddHours(-1)
            },
            new()
            {
                ModuleId = moduleId1,
                HangfireId = "job-002",
                DateExecution = DateTime.UtcNow
            },
            new()
            {
                ModuleId = moduleId2,
                HangfireId = "job-999",
                DateExecution = DateTime.UtcNow
            }
        }.AsQueryable();

        var liensSetMock = new Mock<DbSet<LienHangfireRelanceEntity>>();

        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.Provider)
            .Returns(data.Provider);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.Expression)
            .Returns(data.Expression);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.ElementType)
            .Returns(data.ElementType);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.GetEnumerator())
            .Returns(() => data.GetEnumerator());

        _dbContextMock
            .Setup(c => c.LiensHangfireRelances)
            .Returns(liensSetMock.Object);

        // Act
        var result = _service.RecupererDernierHangfireIdAsync(moduleId1);

        // Assert
        result.Should().Be("job-003");
    }

    [Test]
    public void RecupererDernierHangfireIdAsync_Should_Return_Null_When_No_Lien_For_Module()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var data = new List<LienHangfireRelanceEntity>
        {
            new()
            {
                ModuleId = Guid.NewGuid(),
                HangfireId = "job-001",
                DateExecution = DateTime.UtcNow
            }
        }.AsQueryable();

        var liensSetMock = new Mock<DbSet<LienHangfireRelanceEntity>>();

        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.Provider)
            .Returns(data.Provider);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.Expression)
            .Returns(data.Expression);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.ElementType)
            .Returns(data.ElementType);
        liensSetMock.As<IQueryable<LienHangfireRelanceEntity>>()
            .Setup(m => m.GetEnumerator())
            .Returns(() => data.GetEnumerator());

        _dbContextMock
            .Setup(c => c.LiensHangfireRelances)
            .Returns(liensSetMock.Object);

        // Act
        var result = _service.RecupererDernierHangfireIdAsync(moduleId);

        // Assert
        result.Should().BeNull();
    }

    #endregion
}
