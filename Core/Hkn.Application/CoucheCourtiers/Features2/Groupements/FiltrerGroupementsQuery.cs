using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class FiltrerGroupementsQuery : IRequest<List<Groupement>>
{
    public required GroupementFiltre Filtre { get; set; }
    public Guid? AgenceId { get; set; }

    public class Handler : IRequestHandler<FiltrerGroupementsQuery, List<Groupement>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<Groupement>> Handle(FiltrerGroupementsQuery request, CancellationToken cancellationToken)
        {
            GroupementFiltre? dto = request.Filtre;

            List<Groupement> liste = await _courtiersServices
                .FilterGroupementsAsync(
                    dto,
                    request.AgenceId,
                    cancellationToken);

            return liste;
        }
    }
}
