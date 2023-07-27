using AutoMapper;
using FluentValidation;
using Hkn.Core.Authorization;
using Hkn.Core.Exceptions;
using Hkn.Domain;
using Hkn.Domain.Notes;
using Hkn.Domain.Projet;
using Hkn.Module.Notes.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
    public class ProjetsService : IProjetsServices
    {
        private readonly ILogger<ProjetsService> _logger;
        private readonly IAuthorizationService _authorizationService;

        private readonly HokenDbContext _context;
        private readonly IValidator<Projet> _validator;
        private readonly IMapper _mapper;

        public ProjetsService(
            ILogger<ProjetsService> logger,
            IAuthorizationService authorizationService,
            HokenDbContext context,
            IValidator<Projet> validator,
            IMapper mapper) 
        {
            _logger = logger;
            _authorizationService = authorizationService;
            _context = context;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<Projet> CreateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default)
        {
            _validator.ValidateAndThrow(projet);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Create);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            var entity = _mapper.Map<ProjetEntity>(projet);

            await _context.Projets.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Projet>(entity);
        }

        public async Task<Projet> DeleteProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
        {
            ProjetEntity? entity = await _context.Projets
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity is null) throw new NotFoundResourceException();

            Projet projet = _mapper.Map<Projet>(entity);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Delete);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            _context.Projets.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Projet>(entity);
        }

        public async Task<Projet> GetProjetAsync(ClaimsPrincipal principal, Guid id, CancellationToken cancellationToken = default)
        {
            ProjetEntity? entity = await _context.Projets
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null) throw new NotFoundResourceException();

            Projet projet = _mapper.Map<Projet>(entity);

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            return projet;
        }

        public async Task<IEnumerable<Projet>> GetProjetsAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
        {
            IEnumerable<ProjetEntity> entities = await _context.Projets
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            List<Projet> authorizedProjets = new();

            foreach (Projet projet in _mapper.Map<List<Projet>>(entities))
            {
                var authorizeResult = await _authorizationService
                    .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

                if(authorizeResult.Succeeded) authorizedProjets.Add(projet);
            }

            return authorizedProjets;
        }

        public async Task<Projet> UpdateProjetAsync(ClaimsPrincipal principal, Projet projet, CancellationToken cancellationToken = default)
        {
            ProjetEntity? entity = await _context.Projets
                .Where(x => x.Id == projet.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null) throw new NotFoundResourceException();

            var authorizeResult = await _authorizationService
                .AuthorizeAsync(principal, projet, ProjetResourcePolicies.Read);

            if (!authorizeResult.Succeeded) throw new UnauthorizedAccessResourceException();

            _mapper.Map(projet, entity);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Projet>(entity);
        }
    }
}
