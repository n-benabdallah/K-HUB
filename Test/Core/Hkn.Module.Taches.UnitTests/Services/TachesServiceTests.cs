using AutoMapper;
using Bogus;
using FluentAssertions;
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
        Guid relatedId = (await _context.Taches
            .AsNoTracking()
            .FirstAsync())
            .Related;

        List<Tache> initialTaches = _mapper.Map<List<Tache>>(
            await _context.Taches
            .Where(x => x.Related == relatedId)
            .AsNoTracking()
            .ToListAsync());

        // Act
        IEnumerable<Tache> queriedTaches = await _tachesService.GetTachesByRelatedAsync(relatedId);

        // Assert
        _ = queriedTaches.Should()
            .BeEquivalentTo(queriedTaches);

        _ = _context.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetTachesAsync, retourne toutes les Taches")]
    public async Task GetTachesAsync_ReturnsTaches()
    {
        // Prepare
        List<Tache> initialTaches = _mapper.Map<List<Tache>>(
            await _context.Taches
            //.Include(x => x.AffectationUtilisateur)
            .AsNoTracking()
            .ToListAsync());

        // Act
        IEnumerable<Tache> queriedTaches = await _tachesService.GetTachesAsync();

        // Assert
        _ = queriedTaches.Should().BeEquivalentTo(initialTaches);

        _ = _context.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetTacheAsync avec l'id d'une Tache, retourne la Tache recherché")]
    public async Task GetTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        Tache initialTache = _mapper.Map<Tache>(
            await _context.Taches
            .AsNoTracking()
            .FirstAsync());

        // Act
        Tache queriedTache = await _tachesService.GetTacheAsync(initialTache.Id);

        // Assert
        _ = queriedTache.Should().BeEquivalentTo(initialTache);

        _ = _context.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact(DisplayName = "Appelle CreateTacheAsync avec une nouvelle Tache, retourne la Tache ajouté")]
    public async Task CreateTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        Tache initialTache = new Tache
        {
            Titre = new Faker().Lorem.Lines(1),
            Statut = TacheStatut.Brouillon,
            Related = Guid.NewGuid(),
            Description = new Faker().Lorem.Paragraphs(),
            Visibilite = TacheVisibilite.Courtier,
            Criticite = TacheCriticite.Important,
            Type = TacheType.AffaireNouvelle,
            RelatedType = "projet"
        };

        // Act
        Tache createdTache = await _tachesService.CreateTacheAsync(initialTache);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        _ = createdTache.Should().BeEquivalentTo(initialTache, config => config.Excluding(x => x.Id));

        Tache queriedTache = await _tachesService.GetTacheAsync(createdTache.Id);
        _ = createdTache.Should().BeEquivalentTo(queriedTache);
    }

    [Fact(DisplayName = "Appelle UpdateTacheAsync avec Tache, retourne la Tache mise à jour")]
    public async Task UpdateTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        Tache initialTache = _mapper.Map<Tache>(await _context.Taches.FirstAsync());

        // Act
        initialTache.Description = new Faker().Lorem.Paragraphs(4);
        Tache updatedTache = await _tachesService.UpdateTacheAsync(initialTache);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        _ = updatedTache.Should().BeEquivalentTo(initialTache);

        Tache queriedTache = await _tachesService.GetTacheAsync(updatedTache.Id);
        _ = updatedTache.Should().BeEquivalentTo(queriedTache);
    }

    [Fact(DisplayName = "Appelle DeleteTacheAsync avec l'id d'une Tache, retourne la Tache supprimé")]
    public async Task DeleteTacheAsync_Tache_ReturnsTache()
    {
        // Prepare
        Tache initialTache = _mapper.Map<Tache>(await _context.Taches
            .AsNoTracking()
            .FirstAsync());

        // Act
        Tache deletedTache = await _tachesService.DeleteTacheAsync(initialTache.Id);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        _ = deletedTache.Should().BeEquivalentTo(initialTache);

        await Assert.ThrowsAsync<NotFoundResourceException>(
            async () => await _tachesService.GetTacheAsync(initialTache.Id));

        _ = _context.ChangeTracker.Entries().Should().BeEmpty();
    }
}
