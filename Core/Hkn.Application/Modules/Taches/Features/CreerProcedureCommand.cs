using Hkn.Application.Common;
using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Modules.Taches.Features;

public class CreerProcedureCommand : IRequest<Procedure>
{
    public required Procedure Procedure { get; set; }

    private class Handler : IRequestHandler<CreerProcedureCommand, Procedure>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IProceduresService _proceduresService;
        private readonly IUsersService _usersService;
        private readonly IHokenDbContext _context;

        public Handler(
            IHttpContextAccessor httpContextAccessor,
            IProceduresService proceduresService, 
            IUsersService usersService, 
            IHokenDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _proceduresService = proceduresService;
            _usersService = usersService;
            _context = context;
        }

        public async Task<Procedure> Handle(
            CreerProcedureCommand request, 
            CancellationToken cancellationToken)
        {
            Claim? claim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email);
            User user = await _usersService.GetUserAsync(claim!.Value, cancellationToken);

            request.Procedure.CreatedById = user.Id;

            Procedure procedure = await _proceduresService.CreateProcedureAsync(request.Procedure, cancellationToken);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return procedure;
        }
    }
}
