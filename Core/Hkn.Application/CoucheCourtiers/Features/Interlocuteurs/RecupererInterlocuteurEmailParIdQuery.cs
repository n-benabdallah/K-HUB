using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RecupererInterlocuteurEmailParIdQuery : IRequest<InterlocuteurEmail>
{
    public required Guid EmailId { get; set; }

    private class Handler : IRequestHandler<RecupererInterlocuteurEmailParIdQuery, InterlocuteurEmail>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurEmail> Handle(RecupererInterlocuteurEmailParIdQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurEmail coordonnees = await _courtiersServices
                 .GetInterlocuteurEmailByIdAsync(
                     request.EmailId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}