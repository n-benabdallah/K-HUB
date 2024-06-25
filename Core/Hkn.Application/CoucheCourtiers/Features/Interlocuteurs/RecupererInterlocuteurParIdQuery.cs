using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RecupererInterlocuteurParIdQuery : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererInterlocuteurParIdQuery, Interlocuteur>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(RecupererInterlocuteurParIdQuery request, CancellationToken cancellationToken)
        {
            Interlocuteur interlocuteur = await _courtiersServices
                 .GetInterlocuteurByIdAsync(
                     request.Id,
                     cancellationToken
                 );

            return interlocuteur;
        }
    }
}