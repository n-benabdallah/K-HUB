using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceCoordonneesPostalesParIdQuery : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceCoordonneesPostalesParIdQuery, AgenceCoordonneesPostales>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(RecupererAgenceCoordonneesPostalesParIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                 .GetAgenceCoordonneesPostalesByIdAsync(
                     request.CoordonneesPostalesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}