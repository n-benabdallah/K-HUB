using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Mappings;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienRelances.Enums;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.UnitTests.Modules.Relances.Mappings;

[TestFixture]
public class LienRelanceProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { /* builder.AddConsole(); */ });

        var config = new MapperConfiguration(cfg =>
        {
            // IMPORTANT :
            // LienRelanceProfile contient la map CreerRelanceCommand -> LienRelance
            // et mappe LienRelance.Relance à partir de CreerRelanceCommand.
            // Pour que ça fonctionne, AutoMapper doit aussi connaître
            // la map CreerRelanceCommand -> Relance définie dans RelanceProfile.
            cfg.AddProfile<LienRelanceProfile>();
            cfg.AddProfile<RelanceProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void LienRelanceEntity_Should_Map_To_LienRelance()
    {
        // Arrange
        var entity = new LienRelanceEntity
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienRelanceModuleEnum.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetierEnum.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow.AddMinutes(5),
            SuppressionDate = null,
            EstSupprime = false,
            SuppressionToken = Guid.NewGuid(),
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            SuppressionUserId = Guid.NewGuid()
        };

        // Act
        var dto = _mapper.Map<LienRelance>(entity);

        // Assert – champs structurels
        dto.Id.Should().Be(entity.Id);
        dto.ModuleId.Should().Be(entity.ModuleId);
        dto.Module.Should().Be((LienRelanceModule)entity.Module);
        dto.CoucheMetier.Should().Be((LienRelanceCoucheMetier)entity.CoucheMetier);
        dto.CoucheMetierId.Should().Be(entity.CoucheMetierId);

        // Audit / utilisateur
        dto.CreationDate.Should().Be(entity.CreationDate);
        dto.ModificationDate.Should().Be(entity.ModificationDate);
        dto.SuppressionDate.Should().Be(entity.SuppressionDate);
        dto.EstSupprime.Should().Be(entity.EstSupprime);
        dto.SuppressionToken.Should().Be(entity.SuppressionToken);
        dto.CreationUserId.Should().Be(entity.CreationUserId);
        dto.ModificationUserId.Should().Be(entity.ModificationUserId);
        dto.SuppressionUserId.Should().Be(entity.SuppressionUserId);

        // Le profil ignore Relance dans ce mapping
        dto.Relance.Should().BeNull();
    }

    [Test]
    public void LienRelance_Should_Map_To_LienRelanceEntity()
    {
        // Arrange
        var dto = new LienRelance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            EstSupprime = true,
            SuppressionToken = Guid.NewGuid(),
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            SuppressionUserId = Guid.NewGuid(),
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow.AddMinutes(10),
            SuppressionDate = DateTimeOffset.UtcNow.AddDays(1)
        };

        // Act
        var entity = _mapper.Map<LienRelanceEntity>(dto);

        // Assert – Id mappé (contrairement à LienTache où il était ignoré)
        entity.Id.Should().Be(dto.Id);

        // Champs structurels
        entity.ModuleId.Should().Be(dto.ModuleId);
        entity.Module.Should().Be((LienRelanceModuleEnum)dto.Module);
        entity.CoucheMetier.Should().Be((LienRelanceCoucheMetierEnum)dto.CoucheMetier);
        entity.CoucheMetierId.Should().Be(dto.CoucheMetierId);

        // Audit / utilisateur ignorés par le mapping :
        // ils doivent rester à leur valeur par défaut
        entity.CreationDate.Should().Be(default);
        entity.ModificationDate.Should().Be(default);
        entity.SuppressionDate.Should().BeNull();
        entity.EstSupprime.Should().BeFalse();
        entity.SuppressionToken.Should().BeNull();
        entity.CreationUserId.Should().Be(Guid.Empty);
        entity.ModificationUserId.Should().Be(Guid.Empty);
        entity.SuppressionUserId.Should().BeNull();
    }

    [Test]
    public void CreerRelanceCommand_Should_Map_To_LienRelance()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var cmd = new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.DemandeRIB,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.Mail,
            DebutDate = now.AddDays(1),
            FinDate = now.AddDays(10),

            Module = LienRelanceModule.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        // Act
        var lien = _mapper.Map<LienRelance>(cmd);

        // Assert – champs de liaison
        lien.Module.Should().Be(cmd.Module);
        lien.CoucheMetier.Should().Be(cmd.CoucheMetier);
        lien.CoucheMetierId.Should().Be(cmd.CoucheMetierId);

        // Champs ignorés explicitement dans le Profile
        lien.Id.Should().Be(Guid.Empty);
        lien.ModuleId.Should().Be(Guid.Empty);
        lien.CreationDate.Should().Be(default);
        lien.ModificationDate.Should().Be(default);
        lien.SuppressionDate.Should().BeNull();
        lien.EstSupprime.Should().BeFalse();
        lien.SuppressionToken.Should().BeNull();
        lien.CreationUserId.Should().Be(Guid.Empty);
        lien.ModificationUserId.Should().Be(Guid.Empty);
        lien.SuppressionUserId.Should().BeNull();

        // Et surtout : Relance est mappée via RelanceProfile (CreerRelanceCommand -> Relance)
        lien.Relance.Should().NotBeNull();
        lien.Relance!.Statut.Should().Be(cmd.Statut);
        lien.Relance.Type.Should().Be(cmd.Type);
        lien.Relance.Frequence.Should().Be(cmd.Frequence);
        lien.Relance.Methode.Should().Be(cmd.Methode);
        lien.Relance.DebutDate.Should().Be(cmd.DebutDate);
        lien.Relance.FinDate.Should().Be(cmd.FinDate);

        // Champs ignorés dans RelanceProfile doivent rester à leur valeur par défaut
        lien.Relance.Id.Should().Be(Guid.Empty);
        lien.Relance.ModuleId.Should().Be(Guid.Empty);
    }
}
