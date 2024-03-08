using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;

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
                "Cette note n'existe pas.");
        }

        if (entity.EstSupprime)
        {
            throw new ArgumentException(
                "Cette note a été supprimée.");
        }

        entity = _mapper.Map<TacheEntity>(tache);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Tache>(entity);
    }
}

