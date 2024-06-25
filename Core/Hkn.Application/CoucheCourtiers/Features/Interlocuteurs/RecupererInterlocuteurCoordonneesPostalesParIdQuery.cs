using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RecupererInterlocuteurCoordonneesPostalesParIdQuery : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RecupererInterlocuteurCoordonneesPostalesParIdQuery, InterlocuteurCoordonneesPostales>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(RecupererInterlocuteurCoordonneesPostalesParIdQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                 .GetInterlocuteurCoordonneesPostalesByIdAsync(
                     request.CoordonneesPostalesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}