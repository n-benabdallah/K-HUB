using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceCompagnieIdQuery : IRequest<AgenceCompagnie>
{
    public required Guid CompagnieId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceCompagnieIdQuery, AgenceCompagnie>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCompagnie> Handle(RecupererAgenceCompagnieIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCompagnie compagnie = await _courtiersServices
                 .GetCompagnieIdAsync(
                     request.CompagnieId,
                     cancellationToken
                 );

            return compagnie;
        }
    }
}