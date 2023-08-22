using AutoMapper;
using Bogus;
using FluentAssertions;
using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Core.Exceptions;
using Hkn.Core.UnitTests.Common.Fixtures;
using Hkn.Module.Taches.Services;
using Hkn.Persistence.SqlServer.Context;
using Hkn.UnitTests.Common.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Taches.UnitTests.Services;

// README
// https://learn.microsoft.com/fr-fr/dotnet/core/testing/unit-testing-best-practices
// 

[Collection("Database collection")]
public class TachesServiceTests : IClassFixture<LoggerFixture<TachesService>>, IClassFixture<MapperFixture>
{
    private readonly ILogger<TachesService> _logger;
    private readonly HokenDbContext _context;
    private readonly IMapper _mapper;

    private readonly TachesService _tachesService;

    public TachesServiceTests(
        LoggerFixture<TachesService> loggerFixture,
        DatabaseFixture databaseFixture,
        MapperFixture mapperFixture) 
    {
        _logger = loggerFixture.Logger;
        _context = databaseFixture.Context;
        _mapper = mapperFixture.Mapper;

        _context.ChangeTracker.Clear();

        _tachesService = new TachesService(_logger, _context, _mapper);
    }

    [Fact(DisplayName = "Appelle GetTachesByRelatedAsync avec l'id d'une relation, retourne toutes les Taches de la relation")]
    public async Task GetTachesAsync_RelatedId_ReturnsRelatedTaches()
    {
        // Prepare
        var relatedId = (await _context.Taches
            .AsNoTracking()
            .FirstAsync())
            .Related;

        var initialTaches = _mapper.Map<List<Tache>>(
            await _context.Taches
            .Where(x => x.Related == relatedId)
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedTaches = await _tachesService.GetTachesByRelatedAsync(relatedId);

        // Assert
        queriedTaches.Should()
            .BeEquivalentTo(queriedTaches);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetTachesAsync, retourne toutes les Taches")]
    public async Task GetTachesAsync_ReturnsTaches()
    {
        // Prepare
        var initialTaches = _mapper.Map<List<Tache>>(
            await _context.Taches
            .Include(x => x.AffectationUtilisateur)
            .Include(x => x.CreatedBy)
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedTaches = await _tachesService.GetTachesAsync();

        // Assert
        queriedTaches.Should()
            .BeEquivalentTo(initialTaches);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetTacheAsync avec l'id d'une Tache, retourne la Tache recherché")]
    public async Task GetTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        var initialTache = _mapper.Map<Tache>(
            await _context.Taches
            .AsNoTracking()
            .FirstAsync());

        // Act
        var queriedTache = await _tachesService.GetTacheAsync(initialTache.Id);

        // Assert
        queriedTache.Should()
            .BeEquivalentTo(initialTache);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle CreateTacheAsync avec une nouvelle Tache, retourne la Tache ajouté")]
    public async Task CreateTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        var initialTache = new Tache
        {
            Titre = new Faker().Lorem.Lines(1),
            AccessLevel = new Faker().PickRandom<AccessLevelEnum>(),
            Statut = StatusEnum.Published,
            Related = Guid.NewGuid(),
            Description = new Faker().Lorem.Paragraphs(),
            Type = TacheTypeEnum.AffaireNouvelle,
            CreatedById = Guid.NewGuid(),
        };

        // Act
        var createdTache = await _tachesService.CreateTacheAsync(initialTache);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        createdTache.Should()
            .BeEquivalentTo(initialTache, config => config.Excluding(x => x.Id));

        var queriedTache = await _tachesService.GetTacheAsync(createdTache.Id);
        createdTache.Should()
            .BeEquivalentTo(queriedTache);
    }

    [Fact(DisplayName = "Appelle UpdateTacheAsync avec Tache, retourne la Tache mise à jour")]
    public async Task UpdateTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        var initialTache = _mapper.Map<Tache>(await _context.Taches.FirstAsync());

        // Act
        initialTache.Description = new Faker().Lorem.Paragraphs(4);
        var updatedTache = await _tachesService.UpdateTacheAsync(initialTache);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        updatedTache.Should()
            .BeEquivalentTo(initialTache);

        var queriedTache = await _tachesService.GetTacheAsync(updatedTache.Id);
        updatedTache.Should()
            .BeEquivalentTo(queriedTache);
    }

    [Fact(DisplayName = "Appelle DeleteTacheAsync avec l'id d'une Tache, retourne la Tache supprimé")]
    public async Task DeleteTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        var initialTache = _mapper.Map<Tache>(await _context.Taches
            .AsNoTracking()
            .FirstAsync());

        // Act
        var deletedTache = await _tachesService.DeleteTacheAsync(initialTache.Id);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        deletedTache.Should()
            .BeEquivalentTo(initialTache);

        await Assert.ThrowsAsync<NotFoundResourceException>(
            async () => await _tachesService.GetTacheAsync(initialTache.Id));

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }
}
