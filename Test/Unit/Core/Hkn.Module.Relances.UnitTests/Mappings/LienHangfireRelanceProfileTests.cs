using AutoMapper;
using FluentAssertions;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Module.Relances.Mappings;
using Hkn.Module.Relances.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.UnitTests.Mappings;

[TestFixture]
public class LienHangfireRelanceProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<LienHangfireRelanceProfile>();
        }, loggerFactory);

        _mapper = config.CreateMapper();
    }

    [Test]
    public void LienHangfireRelanceProfile_Configuration_Should_Be_Valid()
    {
        // Assert
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [Test]
    public void Should_Map_LienHangfireRelanceEntity_To_LienHangfireRelance()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-123";
        var dateExecution = DateTime.UtcNow.AddHours(1);

        var entity = new LienHangfireRelanceEntity
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
        };

        // Act
        var model = _mapper.Map<LienHangfireRelance>(entity);

        // Assert
        model.Should().NotBeNull();
        model.ModuleId.Should().Be(entity.ModuleId);
        model.HangfireId.Should().Be(entity.HangfireId);
        model.DateExecution.Should().Be(entity.DateExecution);
    }

    [Test]
    public void Should_Map_LienHangfireRelance_To_LienHangfireRelanceEntity()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        const string hangfireId = "job-456";
        var dateExecution = DateTime.UtcNow.AddHours(2);

        var model = new LienHangfireRelance
        {
            ModuleId = moduleId,
            HangfireId = hangfireId,
            DateExecution = dateExecution
        };

        // Act
        var entity = _mapper.Map<LienHangfireRelanceEntity>(model);

        // Assert
        entity.Should().NotBeNull();
        entity.ModuleId.Should().Be(model.ModuleId);
        entity.HangfireId.Should().Be(model.HangfireId);
        entity.DateExecution.Should().Be(model.DateExecution);
    }
}
