using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceCoordonneesPostalesIdQuery : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceCoordonneesPostalesIdQuery, AgenceCoordonneesPostales>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(RecupererAgenceCoordonneesPostalesIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                 .GetCoordonneesPostalesIdAsync(
                     request.CoordonneesPostalesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}