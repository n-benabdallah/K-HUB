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

    [Test]
    public async Task CreateLienHangfireRelanceAsync_Should_Map_Add_And_Return_Created_Lien()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-123";
        var dateExecution = DateTime.UtcNow;

        var lienModel = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
        };

        var entity = new LienHangfireRelanceEntity
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
        };

        var returnedModel = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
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

        _mapperMock.Verify(m => m.Map<LienHangfireRelanceEntity>(lienModel), Times.Once);
        _liensDbSetMock.Verify(s => s.AddAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
        _mapperMock.Verify(m => m.Map<LienHangfireRelance>(entity), Times.Once);

        _mapperMock.VerifyNoOtherCalls();
        _dbContextMock.VerifyNoOtherCalls();
        _liensDbSetMock.VerifyNoOtherCalls();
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
        Func<Task> act = async () =>
            await _service.CreateLienHangfireRelanceAsync(lienModel, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la création du lien entre Hangfire et la relance.");
        ex.Which.InnerException.Should().BeOfType<InvalidOperationException>();

        _mapperMock.Verify(m => m.Map<LienHangfireRelanceEntity>(lienModel), Times.Once);
        _liensDbSetMock.Verify(s => s.AddAsync(It.IsAny<LienHangfireRelanceEntity>(), It.IsAny<CancellationToken>()), Times.Never);

        _mapperMock.VerifyNoOtherCalls();
        _dbContextMock.VerifyNoOtherCalls();
        _liensDbSetMock.VerifyNoOtherCalls();
    }
}
