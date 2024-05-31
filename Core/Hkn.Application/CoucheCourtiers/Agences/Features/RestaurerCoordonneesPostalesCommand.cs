using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RestaurerCoordonneesPostalesCommand, AgenceCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(RestaurerCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales dtoCoordonneesPostales = await _courtiersServices
                 .GetCoordonneesPostalesIdAsync(
                     request.CoordonneesPostalesId,
                     cancellationToken
                 );

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                .SoftRestoreCoordonneesPostalesAsync(
                    dtoCoordonneesPostales,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}