using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererCoordonneesPostalesIdQuery : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordoonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RecupererCoordonneesPostalesIdQuery, AgenceCoordonneesPostales>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(RecupererCoordonneesPostalesIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                 .GetCoordonneesPostalesIdAsync(
                     request.CoordoonneesPostalesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}