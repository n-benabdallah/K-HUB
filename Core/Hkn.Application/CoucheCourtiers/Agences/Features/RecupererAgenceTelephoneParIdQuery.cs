using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceTelephoneParIdQuery : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceTelephoneParIdQuery, AgenceTelephone>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(RecupererAgenceTelephoneParIdQuery request, CancellationToken cancellationToken)
        {
            AgenceTelephone telephone = await _courtiersServices
                 .GetAgenceTelephoneByIdAsync(
                     request.TelephoneId,
                     cancellationToken
                 );

            return telephone;
        }
    }
}