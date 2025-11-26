using AutoMapper;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Module.Taches.Mappings;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using System.Runtime.CompilerServices;

namespace Hkn.Module.Taches.UnitTests.Mappings;

[TestFixture]
public class MappingTests
{
    private readonly IConfigurationProvider _configuration;
    private readonly IMapper _mapper;

    public MappingTests()
    {
        //_configuration = new MapperConfiguration(config =>
        //    config.AddMaps(Assembly.GetAssembly(typeof(TacheProfile))));
        ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole()); // ou builder => { } si tu n’as pas besoin d’afficher
        _configuration = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(TacheProfile).Assembly),
            loggerFactory
        );
        _mapper = _configuration.CreateMapper();
    }

    [Test]
    [TestCase(typeof(TacheEntity), typeof(Tache))]
    [TestCase(typeof(Tache), typeof(TacheEntity))]
    public void ModuleTachesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
    {
        object instance = GetInstanceOf(source);

        _ = _mapper.Map(instance, source, destination);
    }

    private static object GetInstanceOf(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) != null)
            return Activator.CreateInstance(type)!;

        // Type without parameterless constructor
        return RuntimeHelpers.GetUninitializedObject(type);
    }
}
