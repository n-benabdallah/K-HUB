using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceEmailParIdQuery : IRequest<AgenceEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceEmailParIdQuery, AgenceEmail>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceEmail> Handle(RecupererAgenceEmailParIdQuery request, CancellationToken cancellationToken)
        {
            AgenceEmail coordonnees = await _courtiersServices
                 .GetAgenceEmailByIdAsync(
                     request.EmailId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}