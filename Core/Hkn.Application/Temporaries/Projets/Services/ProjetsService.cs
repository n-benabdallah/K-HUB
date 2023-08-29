using AutoMapper;
using FluentValidation;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Core.Authorization;
using Hkn.Core.Exceptions;
using Hkn.Domain.Temporaries.Projets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Services;

public class ProjetsService : IProjetsService
{
    private readonly ILogger<ProjetsService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public ProjetsService(
        ILogger<ProjetsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Projet> CreateProjetAsync(Projet projet, CancellationToken cancellationToken = default)
    {
        ProjetEntity entity = _mapper.Map<ProjetEntity>(projet);

        _ = await _context.Projets.AddAsync(entity, cancellationToken);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }

    public async Task<Projet> DeleteProjetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Projets
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity is null) throw new NotFoundResourceException(id);

        Projet projet = _mapper.Map<Projet>(entity);

        _ = _context.Projets.Remove(entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }

    public async Task<Projet> GetProjetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Projets
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException(id);

        Projet projet = _mapper.Map<Projet>(entity);
        return projet;
    }

    public async Task<IEnumerable<Projet>> GetProjetsAsync(CancellationToken cancellationToken = default)
    {
        IEnumerable<ProjetEntity> entities = await _context.Projets
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Projet>>(entities);
    }

    public async Task<IEnumerable<Projet>> GetProjetsAsync(
        IEnumerable<Guid> projetIds, 
        CancellationToken cancellationToken = default)
    {
        IEnumerable<ProjetEntity> entities = await _context.Projets
            .Where(x => projetIds.Contains(x.Id))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<Projet>>(entities);
    }

    public async Task<Projet> UpdateProjetAsync(Projet projet, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Projets
            .Where(x => x.Id == projet.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException(projet.Id);

        _ = _mapper.Map(projet, entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }
}
