using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienRelances.Enums;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Application.LienTaches.Enums;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Application.UnitTests.Common.Mappings;
public class MappingTests
{
    private readonly IConfigurationProvider _configuration;
    private readonly IMapper _mapper;

    public MappingTests()
    {
        _configuration = new MapperConfiguration(config =>
            config.AddMaps(Assembly.GetAssembly(typeof(IHokenDbContext))));

        _mapper = _configuration.CreateMapper();
    }

    [Test]
    public void ShouldHaveValidConfiguration()
    {
        _configuration.AssertConfigurationIsValid();
    }

    [Test]
    [TestCase(typeof(CreerNoteCommand), typeof(Note))]
    [TestCase(typeof(CreerNoteCommand), typeof(LiaisonNote))]
    [TestCase(typeof(LiaisonNote), typeof(LiaisonNoteEntity))]
    [TestCase(typeof(LiaisonNoteEntity), typeof(LiaisonNote))]
    [TestCase(typeof(LiaisonNoteCoucheMetier), typeof(LiaisonNoteCoucheMetierEnum))]
    [TestCase(typeof(LiaisonNoteCoucheMetierEnum), typeof(LiaisonNoteCoucheMetier))]
    public void NotesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
    {
        object instance = GetInstanceOf(source);

        _ = _mapper.Map(instance, source, destination);
    }

    [Test]
    [TestCase(typeof(CreerTacheCommand), typeof(Tache))]
    [TestCase(typeof(CreerTacheCommand), typeof(LiaisonTache))]
    [TestCase(typeof(LiaisonTache), typeof(LiaisonTacheEntity))]
    [TestCase(typeof(LiaisonTacheEntity), typeof(LiaisonTache))]
    [TestCase(typeof(LiaisonTacheCoucheMetier), typeof(LiaisonTacheCoucheMetierEnum))]
    [TestCase(typeof(LiaisonTacheCoucheMetierEnum), typeof(LiaisonTacheCoucheMetier))]
    public void TachesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
    {
        object instance = GetInstanceOf(source);

        _ = _mapper.Map(instance, source, destination);
    }

    [Test]
    [TestCase(typeof(CreerRelanceCommand), typeof(Relance))]
    [TestCase(typeof(CreerRelanceCommand), typeof(LiaisonRelance))]
    [TestCase(typeof(LiaisonRelance), typeof(LiaisonRelanceEntity))]
    [TestCase(typeof(LiaisonRelanceEntity), typeof(LiaisonRelance))]
    [TestCase(typeof(LiaisonRelanceCoucheMetier), typeof(LiaisonRelanceCoucheMetierEnum))]
    [TestCase(typeof(LiaisonRelanceCoucheMetierEnum), typeof(LiaisonRelanceCoucheMetier))]
    public void RelancesMapping_Should_SupportMappingFromSourceToDestination(Type source, Type destination)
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
