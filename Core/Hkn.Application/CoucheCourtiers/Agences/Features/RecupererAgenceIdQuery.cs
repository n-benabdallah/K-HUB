using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceIdQuery : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceIdQuery, Agence>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(RecupererAgenceIdQuery request, CancellationToken cancellationToken)
        {
            // TODO : renvoyer les coordonnées, email, tel etc avec les infos d'une agence ?
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.Id,
                     cancellationToken
                 );

            return agence;
        }
    }
}