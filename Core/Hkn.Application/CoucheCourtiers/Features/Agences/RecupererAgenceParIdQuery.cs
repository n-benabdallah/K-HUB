using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RecupererAgenceParIdQuery : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceParIdQuery, Agence>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(RecupererAgenceParIdQuery request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.Id,
                     true,
                     cancellationToken
                 );

            return agence;
        }
    }
}