using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class RecupererGroupementParIdQuery : IRequest<Groupement>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererGroupementParIdQuery, Groupement>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<Groupement> Handle(RecupererGroupementParIdQuery request, CancellationToken cancellationToken)
        {
            Groupement groupement = await _courtiersServices
                 .GetGroupementByIdAsync(
                     request.Id,
                     cancellationToken
                 );

            return groupement;
        }
    }
}