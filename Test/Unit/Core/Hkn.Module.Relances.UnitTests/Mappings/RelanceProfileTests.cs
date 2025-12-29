using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Modules.Relances.Enums;
using Hkn.Module.Relances.Mappings;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.UnitTests.Mappings;

[TestFixture]
public class RelanceProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var loggerFactory = LoggerFactory.Create(builder => { } /* builder.AddConsole() */);
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RelanceProfile>();
        }, loggerFactory);

        _mapper = config.CreateMapper();
    }

    [Test]
    public void RelanceProfile_Configuration_Should_Be_Valid()
    {
        // Assert
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [Test]
    public void Should_Map_RelanceEntity_To_Relance()
    {
        // Arrange
        var entityId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var debut = DateTimeOffset.UtcNow.AddDays(1);
        var fin = DateTimeOffset.UtcNow.AddDays(10);

        var entity = new RelanceEntity
        {
            Id = entityId,
            ApplicationId = applicationId,
            Statut = RelanceStatutEnum.Echoue,
            Frequence = RelanceFrequenceEnum.UniqueImmediat,
            DebutDate = debut,
            FinDate = fin,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var model = _mapper.Map<Relance>(entity);

        // Assert
        model.Should().NotBeNull();

        // Mapping spécifique du profil :
        // .ForMember(e => e.Id,       o => o.MapFrom(n => n.ApplicationId))
        // .ForMember(e => e.ModuleId, o => o.MapFrom(n => n.Id))
        model.Id.Should().Be(entity.ApplicationId);
        model.ModuleId.Should().Be(entity.Id);

        // Enums : on vérifie que les valeurs numériques sont conservées
        ((int)model.Statut).Should().Be((int)entity.Statut);
        ((int)model.Frequence).Should().Be((int)entity.Frequence);

        // Dates
        model.DebutDate.Should().Be(entity.DebutDate);
        model.FinDate.Should().Be(entity.FinDate);
    }

    [Test]
    public void Should_Map_Relance_To_RelanceEntity()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var debut = DateTimeOffset.UtcNow.AddDays(-3);
        var fin = DateTimeOffset.UtcNow.AddDays(5);

        var model = new Relance
        {
            ModuleId = moduleId,
            Id = applicationId,
            Statut = RelanceStatut.Annule,
            Frequence = RelanceFrequence.UniqueImmediat,
            DebutDate = debut,
            FinDate = fin
        };

        // Act
        var entity = _mapper.Map<RelanceEntity>(model);

        // Assert
        entity.Should().NotBeNull();

        // ReverseMap du profil :
        // entity.Id            <= model.ModuleId
        // entity.ApplicationId <= model.Id
        entity.Id.Should().Be(model.ModuleId);
        entity.ApplicationId.Should().Be(model.Id);

        ((int)entity.Statut).Should().Be((int)model.Statut);
        ((int)entity.Frequence).Should().Be((int)model.Frequence);

        entity.DebutDate.Should().Be(model.DebutDate);
        entity.FinDate.Should().Be(model.FinDate);
    }
}
