using AutoMapper;
using Bogus;
using FluentAssertions;
using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Core.Exceptions;
using Hkn.Core.UnitTests.Common.Fixtures;
using Hkn.Module.Procedures.Services;
using Hkn.Persistence.SqlServer.Context;
using Hkn.UnitTests.Common.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Procedures.UnitTests.Services;

// README
// https://learn.microsoft.com/fr-fr/dotnet/core/testing/unit-testing-best-practices
// 

[Collection("Database collection")]
public class ProceduresServiceTests : IClassFixture<LoggerFixture<ProceduresService>>, IClassFixture<MapperFixture>
{
    private readonly ILogger<ProceduresService> _logger;
    private readonly HokenDbContext _context;
    private readonly IMapper _mapper;

    private readonly ProceduresService _proceduresService;

    public ProceduresServiceTests(
        LoggerFixture<ProceduresService> loggerFixture,
        DatabaseFixture databaseFixture,
        MapperFixture mapperFixture) 
    {
        _logger = loggerFixture.Logger;
        _context = databaseFixture.Context;
        _mapper = mapperFixture.Mapper;

        _context.ChangeTracker.Clear();

        _proceduresService = new ProceduresService(_logger, _context, _mapper);
    }

    [Fact(DisplayName = "Appelle GetProceduresByRelatedTacheTypeAsync avec un type défini, retourne toutes les Procedures de la relation")]
    public async Task GetProceduresAsync_RelatedTacheType_ReturnsRelatedProcedures()
    {
        // Prepare
        var relatedType = (await _context.Procedures
            .AsNoTracking()
            .FirstAsync())
            .RelatedTacheType;

        var initialProcedures = _mapper.Map<List<Procedure>>(
            await _context.Procedures
            .Where(x => x.RelatedTacheType == Domain.Enums.Taches.TacheTypeEnum.AffaireNouvelle)
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedProcedures = await _proceduresService.GetProceduresByRelatedTacheTypeAsync(
            _mapper.Map<TacheTypeEnum>(relatedType));

        // Assert
        queriedProcedures.Should()
            .BeEquivalentTo(queriedProcedures);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetProceduresAsync, retourne toutes les Procedures")]
    public async Task GetProceduresAsync_ReturnsProcedures()
    {
        // Prepare
        var initialProcedures = _mapper.Map<List<Procedure>>(
            await _context.Procedures
            .AsNoTracking()
            .ToListAsync());

        // Act
        var queriedProcedures = await _proceduresService.GetProceduresAsync();

        // Assert
        queriedProcedures.Should()
            .BeEquivalentTo(initialProcedures);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle GetProcedureAsync avec l'id d'une Procedure, retourne la Procedure recherché")]
    public async Task GetProcedureAsync_Procedure_ReturnsProcedure()
    {
        // Prepare
        var initialProcedure = _mapper.Map<Procedure>(
            await _context.Procedures
            .AsNoTracking()
            .FirstAsync());

        // Act
        var queriedProcedure = await _proceduresService.GetProcedureAsync(initialProcedure.Id);

        // Assert
        queriedProcedure.Should()
            .BeEquivalentTo(initialProcedure);

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }

    [Fact(DisplayName = "Appelle CreateProcedureAsync avec une nouvelle Procedure, retourne la Procedure ajouté")]
    public async Task CreateProcedureAsync_Procedure_ReturnsProcedure()
    {
        // Prepare
        var initialProcedure = new Procedure
        {
            Synopsis = new Faker().Lorem.Lines(4),
            Corpus = new Faker().Lorem.Paragraph(8),
            Titre = new Faker().Lorem.Lines(1),
            CreatedById = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
        };

        // Act
        var createdProcedure = await _proceduresService.CreateProcedureAsync(initialProcedure);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        createdProcedure.Should()
            .BeEquivalentTo(initialProcedure, config => config.Excluding(x => x.Id));

        var queriedProcedure = await _proceduresService.GetProcedureAsync(createdProcedure.Id);
        createdProcedure.Should()
            .BeEquivalentTo(queriedProcedure);
    }

    [Fact(DisplayName = "Appelle UpdateProcedureAsync avec Procedure, retourne la Procedure mise à jour")]
    public async Task UpdateProcedureAsync_Procedure_ReturnsProcedure()
    {
        // Prepare
        var initialProcedure = _mapper.Map<Procedure>(await _context.Procedures.FirstAsync());

        // Act
        initialProcedure.Corpus = new Faker().Lorem.Paragraphs(4);
        var updatedProcedure = await _proceduresService.UpdateProcedureAsync(initialProcedure);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        updatedProcedure.Should()
            .BeEquivalentTo(initialProcedure);

        var queriedProcedure = await _proceduresService.GetProcedureAsync(updatedProcedure.Id);
        updatedProcedure.Should()
            .BeEquivalentTo(queriedProcedure);
    }

    [Fact(DisplayName = "Appelle DeleteProcedureAsync avec l'id d'une Procedure, retourne la Procedure supprimé")]
    public async Task DeleteProcedureAsync_Procedure_ReturnsProcedure()
    {
        // Prepare
        var initialProcedure = _mapper.Map<Procedure>(await _context.Procedures
            .AsNoTracking()
            .FirstAsync());

        // Act
        var deletedProcedure = await _proceduresService.DeleteProcedureAsync(initialProcedure.Id);
        await _context.SaveChangesAsync(); // Service are not allowed to persist the transaction

        // Assert
        deletedProcedure.Should()
            .BeEquivalentTo(initialProcedure);

        await Assert.ThrowsAsync<NotFoundResourceException>(
            async () => await _proceduresService.GetProcedureAsync(initialProcedure.Id));

        _context.ChangeTracker
            .Entries()
            .Should()
            .BeEmpty();
    }
}
