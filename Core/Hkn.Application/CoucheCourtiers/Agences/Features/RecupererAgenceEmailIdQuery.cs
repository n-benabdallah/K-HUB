using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceEmailIdQuery : IRequest<AgenceEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceEmailIdQuery, AgenceEmail>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(RecupererAgenceEmailIdQuery request, CancellationToken cancellationToken)
        {
            AgenceEmail coordonnees = await _courtiersServices
                 .GetEmailIdAsync(
                     request.EmailId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}