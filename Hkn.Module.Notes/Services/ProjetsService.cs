using AutoMapper;
using FluentValidation;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Interfaces;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Core.Authorization;
using Hkn.Core.Exceptions;
using Hkn.Domain.Projet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Hkn.Module.Notes.Services;

public class ProjetsService : IProjetsService
{
    private readonly ILogger<ProjetsService> _logger;
    private readonly IAuthorizationService _authorizationService;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public ProjetsService(
        ILogger<ProjetsService> logger,
        IAuthorizationService authorizationService,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _authorizationService = authorizationService;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Projet> CreateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default)
    {
        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Create);

        if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

        ProjetEntity entity = _mapper.Map<ProjetEntity>(projet);

        _ = await _context.Set<ProjetEntity>().AddAsync(entity, cancellationToken);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }

    public async Task<Projet> DeleteProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Set<ProjetEntity>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity is null) throw new NotFoundResourceException();

        Projet projet = _mapper.Map<Projet>(entity);

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Delete);

        if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

        _ = _context.Set<ProjetEntity>().Remove(entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }

    public async Task<Projet> GetProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Set<ProjetEntity>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException();

        Projet projet = _mapper.Map<Projet>(entity);

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

        if (!authorizeResult.Succeeded)
            throw new UnauthorizedAccessResourceException();

        return projet;
    }

    public async Task<IEnumerable<Projet>> GetProjetsAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        IEnumerable<ProjetEntity> entities = await _context.Set<ProjetEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        List<Projet> authorizedProjets = new();

        List<Projet> projets = _mapper.Map<List<Projet>>(entities);

        foreach (Projet projet in projets)
        {
            AuthorizationResult authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

            if (authorizeResult.Succeeded)
                authorizedProjets.Add(projet);
        }

        return authorizedProjets;
    }

    public async Task<Projet> UpdateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default)
    {
        ProjetEntity? entity = await _context.Set<ProjetEntity>()
            .Where(x => x.Id == projet.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException();

        AuthorizationResult authorizeResult = await _authorizationService
            .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

        if (!authorizeResult.Succeeded)
            throw new UnauthorizedAccessResourceException();

        _ = _mapper.Map(projet, entity);
        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Projet>(entity);
    }
}
