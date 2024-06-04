using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceTelephoneIdQuery : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceTelephoneIdQuery, AgenceTelephone>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(RecupererAgenceTelephoneIdQuery request, CancellationToken cancellationToken)
        {
            AgenceTelephone telephone = await _courtiersServices
                 .GetTelephoneIdAsync(
                     request.TelephoneId,
                     cancellationToken
                 );

            return telephone;
        }
    }
}