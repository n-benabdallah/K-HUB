using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Mappings;
using Hkn.Application.Modules.Relances.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.UnitTests.Modules.Relances.Mappings;

[TestFixture]
public class RelanceProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void Setup()
    {
        var loggerFactory = LoggerFactory.Create(builder => { /* builder.AddConsole(); */ });

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RelanceProfile>();
        }, loggerFactory);

        // Vérifie que la config AutoMapper est cohérente
        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Test]
    public void CreerRelanceCommand_Should_Map_To_Relance()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var cmd = new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.DemandeRIB,            // adapte si nécessaire
            Frequence = RelanceFrequence.UniqueImmediat,
            Methode = RelanceMethode.Mail,            // idem
            DebutDate = now,
            FinDate = now.AddDays(5),

            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances
        };

        // Act
        var relance = _mapper.Map<Relance>(cmd);

        // Assert
        relance.Should().NotBeNull();

        // Champs mappés 1:1
        relance.Statut.Should().Be(cmd.Statut);
        relance.Type.Should().Be(cmd.Type);
        relance.Frequence.Should().Be(cmd.Frequence);
        relance.Methode.Should().Be(cmd.Methode);
        relance.DebutDate.Should().Be(cmd.DebutDate);
        relance.FinDate.Should().Be(cmd.FinDate);

        // Champs ignorés explicitement dans RelanceProfile
        relance.Id.Should().Be(Guid.Empty);
        relance.ModuleId.Should().Be(Guid.Empty);
    }

    [Test]
    public void Relance_Should_Map_To_CreerRelanceCommand()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var relance = new Relance
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = RelanceStatut.EnCours,
            Type = RelanceType.DemandeRIB,
            Frequence = RelanceFrequence.Mensuel,
            Methode = RelanceMethode.SMS,        // si tu as cette valeur, sinon adapte
            DebutDate = now.AddDays(1),
            FinDate = now.AddDays(10)
        };

        // Act
        var cmd = _mapper.Map<CreerRelanceCommand>(relance);

        // Assert
        cmd.Should().NotBeNull();

        // Champs mappés 1:1
        cmd.Statut.Should().Be(relance.Statut);
        cmd.Type.Should().Be(relance.Type);
        cmd.Frequence.Should().Be(relance.Frequence);
        cmd.Methode.Should().Be(relance.Methode);
        cmd.DebutDate.Should().Be(relance.DebutDate);
        cmd.FinDate.Should().Be(relance.FinDate);

        // Champs ignorés explicitement dans RelanceProfile
        // (donc laissés à leur valeur par défaut)
        cmd.CoucheMetier.Should().Be(default);
        cmd.CoucheMetierId.Should().Be(Guid.Empty);
        cmd.Module.Should().Be(default);
    }
}
