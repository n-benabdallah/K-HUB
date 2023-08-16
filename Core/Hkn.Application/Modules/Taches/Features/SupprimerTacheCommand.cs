using Hkn.Application.Common;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;


public class SupprimerTacheCommand : IRequest<Tache>
{
    public required Guid TacheId { get; set; }

    private class Handler : IRequestHandler<SupprimerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IUsersService _usersService;
        private readonly IHokenDbContext _context;

        public Handler(
            ITachesService tachesServices,
            IUsersService usersService,
            IHokenDbContext context)
        {
            _tachesServices = tachesServices;
            _usersService = usersService;
            _context = context;
        }

        public async Task<Tache> Handle(
            SupprimerTacheCommand request,
            CancellationToken cancellationToken)
        {
            Tache tache = await _tachesServices.DeleteTacheAsync(request.TacheId, cancellationToken);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}