using AutoMapper;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Module.Relances.Mappings;
using Hkn.Module.Relances.Models;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Hkn.Module.Relances.UnitTests.Mappings;

public class MappingTests
{
    private readonly IConfigurationProvider _configuration;
    private readonly IMapper _mapper;

    public MappingTests()
    {
        //_configuration = new MapperConfiguration(config =>
        //    config.AddMaps(Assembly.GetAssembly(typeof(RelanceProfile))));
        ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole()); // ou builder => { } si tu n’as pas besoin d’afficher
        _configuration = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(RelanceProfile).Assembly),
            loggerFactory
        );
        _mapper = _configuration.CreateMapper();
    }

    [Test]
    [TestCase(typeof(RelanceEntity), typeof(Relance))]
    [TestCase(typeof(Relance), typeof(RelanceEntity))]
    public void ModuleRelancesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
    {
        object instance = GetInstanceOf(source);

        _ = _mapper.Map(instance, source, destination);
    }

    [Test]
    [TestCase(typeof(LienHangfireRelanceEntity), typeof(LienHangfireRelance))]
    [TestCase(typeof(LienHangfireRelance), typeof(LienHangfireRelanceEntity))]
    public void ModuleHangfireRelancesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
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
