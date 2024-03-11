using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Hkn.Application.Modules.Notes.Models;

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

    public async Task<Tache> CreateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity entity = _mapper.Map<TacheEntity>(tache);

        _ = await _context.Taches.AddAsync(entity, cancellationToken);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }
    public async Task<Tache> UpdateTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {

        TacheEntity? entity = await _context.Taches.FindAsync([tache.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache a été supprimée.");
        }

        entity = _mapper.Map<TacheEntity>(tache);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> DeleteTacheAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FindAsync([tache.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache a déjà été supprimée.");
        }

        _ = _context.Taches.Remove(entity);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> GetTacheIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FindAsync([id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> GetTacheExterneIdAsync(Guid externeId, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FirstOrDefaultAsync(q => q.ExterneId == externeId, cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        return _mapper.Map<Tache>(entity);
    }

    public async Task<Tache> RestoreTaskAsync(Tache tache, CancellationToken cancellationToken = default)
    {
        TacheEntity? entity = await _context.Taches.FindAsync([tache.Id], cancellationToken: cancellationToken);

        if (entity == null)
        {
            throw new ArgumentException(
                "Cette tache n'existe pas.");
        }

        if (!entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette tache n'a pas été supprimée.");
        }

        entity.EstSupprime = false;
        entity.SuppressionDate = null;

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }
}

