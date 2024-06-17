using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceCompagnieParIdQuery : IRequest<AgenceCompagnie>
{
    public required Guid CompagnieId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceCompagnieParIdQuery, AgenceCompagnie>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCompagnie> Handle(RecupererAgenceCompagnieParIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCompagnie compagnie = await _courtiersServices
                 .GetCompagnieByIdAsync(
                     request.CompagnieId,
                     cancellationToken
                 );

            return compagnie;
        }
    }
}