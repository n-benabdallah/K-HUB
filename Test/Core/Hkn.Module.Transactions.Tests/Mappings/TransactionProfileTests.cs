using System;
using System.Reflection;
using AutoMapper;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace Hkn.Module.Transactions.Tests.Mappings;

[TestFixture]
public class TransactionProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        // Charge explicitement l’assembly du module
        var moduleAssembly = Assembly.Load("Hkn.Module.Transactions");

        var configuration = new MapperConfiguration(
            cfg =>
            {
                // Récupère le profil interne du module
                var profileType = moduleAssembly.GetType(
                    "Hkn.Module.Transactions.Mappings.TransactionProfile",
                    throwOnError: true
                );

                var profileInstance = (Profile)Activator.CreateInstance(profileType!)!;
                cfg.AddProfile(profileInstance);
            },
            NullLoggerFactory.Instance
        );

        _mapper = configuration.CreateMapper();
    }

    [Test]
    public void Should_Map_TransactionEntity_To_Transaction_With_Id_And_ModuleId_Swapped()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var appId = Guid.NewGuid();

        // Instanciation "normale" de l’entity
        var entity = new TransactionEntity
        {
            Id = moduleId,
            ApplicationId = appId,
            Libelle = "test",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
            // Si le compilateur te signale d'autres "required",
            // ajoute-les ici avec une valeur par défaut cohérente.
        };

        // Act
        var result = _mapper.Map<Transaction>(entity);

        // Assert
        Assert.That(result.Id, Is.EqualTo(appId), "Id doit venir de ApplicationId");
        Assert.That(result.ModuleId, Is.EqualTo(moduleId), "ModuleId doit venir de Id");
    }

    [Test]
    public void Should_Map_Transaction_To_TransactionEntity_With_Id_And_ModuleId_Swapped()
    {
        // Arrange
        var appId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();

        // Instanciation "normale" du modèle applicatif
        var model = new Transaction
        {
            Id = appId,
            ModuleId = moduleId,
            Libelle = "test",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
            // idem ici : si le compilateur râle sur d’autres "required",
            // ajoute-les avec une valeur par défaut.
        };

        // Act
        var entity = _mapper.Map<TransactionEntity>(model);

        // Assert
        Assert.That(entity.ApplicationId, Is.EqualTo(appId), "ApplicationId doit venir de Id");
        Assert.That(entity.Id, Is.EqualTo(moduleId), "Id doit venir de ModuleId");
    }
}
