using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Notes.Entities;
using Hkn.Module.Notes.Mappings;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Hkn.Module.Notes.UnitTests.Mappings;
public class MappingTests
{
    private readonly IConfigurationProvider _configuration;
    private readonly IMapper _mapper;

    public MappingTests()
    {
        _configuration = new MapperConfiguration(config =>
            config.AddMaps(Assembly.GetAssembly(typeof(NoteProfile))));

        _mapper = _configuration.CreateMapper();
    }

    [Test]
    public void ShouldHaveValidConfiguration()
    {
        _configuration.AssertConfigurationIsValid();
    }

    [Test]
    [TestCase(typeof(NoteEntity), typeof(Note))]
    [TestCase(typeof(Note), typeof(NoteEntity))]
    public void ModuleNotesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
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
