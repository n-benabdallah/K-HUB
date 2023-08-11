using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Features;

public class CreerTacheCommand : IRequest<Tache>
{
    public required Tache Tache { get; set; }

    private class Handler : IRequestHandler<CreerTacheCommand, Tache>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITachesService _tachesServices;
        private readonly IUsersService _usersService;
        private readonly IHokenDbContext _context;

        public Handler(
            IHttpContextAccessor httpContextAccessor, 
            ITachesService tachesServices, 
            IUsersService usersService, 
            IHokenDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _tachesServices = tachesServices;
            _usersService = usersService;
            _context = context;
        }

        public async Task<Tache> Handle(
            CreerTacheCommand request, 
            CancellationToken cancellationToken)
        {
            Claim? claim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Email);
            User user = await _usersService.GetUserAsync(claim!.Value, cancellationToken);

            request.Tache.CreatedById = user.Id;

            Tache tache = await _tachesServices.CreateTacheAsync(request.Tache, cancellationToken);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
