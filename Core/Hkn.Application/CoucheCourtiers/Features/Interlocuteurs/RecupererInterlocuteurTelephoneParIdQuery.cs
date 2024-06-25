using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RecupererInterlocuteurTelephoneParIdQuery : IRequest<InterlocuteurTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RecupererInterlocuteurTelephoneParIdQuery, InterlocuteurTelephone>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurTelephone> Handle(RecupererInterlocuteurTelephoneParIdQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurTelephone telephone = await _courtiersServices
                 .GetInterlocuteurTelephoneByIdAsync(
                     request.TelephoneId,
                     cancellationToken
                 );

            return telephone;
        }
    }
}