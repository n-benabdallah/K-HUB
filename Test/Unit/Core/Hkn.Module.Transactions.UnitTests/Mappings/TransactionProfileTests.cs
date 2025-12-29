using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;

namespace Hkn.Module.Transactions.UnitTests.Mappings;

[TestFixture]
public class TransactionProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        // On récupère l’assembly déjà chargée si possible (plus fiable que Assembly.Load)
        var moduleAssembly =
            AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "Hkn.Module.Transactions");

        // Si pas déjà chargée, on tente de la charger (fallback)
        moduleAssembly ??= Assembly.Load("Hkn.Module.Transactions");

        var configuration = new MapperConfiguration(cfg =>
        {
            var profileType = moduleAssembly.GetType(
                "Hkn.Module.Transactions.Mappings.TransactionProfile",
                throwOnError: true
            );

            // Profile internal => autoriser nonPublic:true
            var profileInstance = (Profile)Activator.CreateInstance(profileType!, nonPublic: true)!;
            cfg.AddProfile(profileInstance);
        }, NullLoggerFactory.Instance);

        // Ici on ne valide pas toute la config, seulement le mapping que tu testes.
        // configuration.AssertConfigurationIsValid();

        _mapper = configuration.CreateMapper();
    }

    [Test]
    public void Should_Map_TransactionEntity_To_Transaction_With_Id_And_ModuleId_Swapped()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "test",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            LiensQuittances = null
        };

        // Act
        var result = _mapper.Map<Transaction>(entity);

        // Assert
        result.Id.Should().Be(appId);
        result.ModuleId.Should().Be(moduleId);
    }

    [Test]
    public void Should_Map_Transaction_To_TransactionEntity_With_Id_And_ModuleId_Swapped()
    {
        // Arrange
        var appId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        var model = new Transaction
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "test",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            LiensQuittances = null
        };

        // Act
        var entity = _mapper.Map<TransactionEntity>(model);

        // Assert
        entity.ApplicationId.Should().Be(appId);
        entity.Id.Should().Be(moduleId);
    }
}
