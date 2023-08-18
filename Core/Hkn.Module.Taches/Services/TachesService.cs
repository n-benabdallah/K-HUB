using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Core.Exceptions;
using Hkn.Domain.Notes;
using Hkn.Domain.Taches;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace Hkn.Module.Taches.Services;

public class TachesService : ITachesService
{
    private readonly ILogger<TachesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public TachesService(
        ILogger<TachesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Tache>> GetTachesAsync(
        CancellationToken cancellationToken = default)
    {
        List<TacheEntity> taches = await _context.Taches
            .Include(x => x.AffectationUtilisateur)
            .Include(x => x.CreatedBy)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Tache>>(taches);
    }

    public async Task<Tache> GetTacheAsync(
        Guid id, 
        CancellationToken cancellationToken = default)
    {
        TacheEntity? tache = await _context.Taches
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (tache is null)
            throw new NotFoundResourceException(id);

        return _mapper.Map<Tache>(tache);
    }

    public async Task<IEnumerable<Tache>> GetTachesByUtilisateurAffecteAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        List<TacheEntity> taches = await _context.Taches
            .Where(x => x.CreatedById == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Tache>>(taches);
    }

    public async Task<IEnumerable<Tache>> GetTachesByDateAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        DateTimeOffset startDateTime = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue));
        DateTimeOffset endDateTime = new DateTimeOffset(date.ToDateTime(TimeOnly.MaxValue));

        List<TacheEntity> taches = await _context.Taches
            .Where(
                x => x.CreatedAt.Ticks > startDateTime.Ticks 
                    && x.CreatedAt.Ticks < endDateTime.Ticks)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Tache>>(taches);
    }

    public async Task<IEnumerable<Tache>> GetTachesByRelatedAsync(
        Guid relatedId, 
        CancellationToken cancellationToken = default)
    {
        List<TacheEntity> taches = await _context.Taches
            .Where(x => x.Related == relatedId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Tache>>(taches);
    }

    public async Task<Tache> CreateTacheAsync(
        Tache tache, 
        CancellationToken cancellationToken = default)
    {
        TacheEntity entity = _mapper.Map<TacheEntity>(tache);
        _ = await _context.Taches.AddAsync(entity, cancellationToken);

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches
            .Where(x => x.Id == tache.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException(tache.Id);

        _ = _mapper.Map(tache, entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(source: entity);
    }

    public async Task<Tache> DeleteTacheAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity is null)
            throw new NotFoundResourceException(id);

        Tache tache = _mapper.Map<Tache>(entity);

        _ = _context.Taches.Remove(entity);

        return _mapper.Map<Tache>(entity);
    }

}
