using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class FiltrerAgencesQuery : IRequest<List<Agence>>
{
    public Guid? GroupementId { get; set; }
    public required AgenceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgencesQuery, List<Agence>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<Agence>> Handle(FiltrerAgencesQuery request, CancellationToken cancellationToken)
        {
            AgenceFiltre? dto = request.Filtre;

            List<Agence> liste = await _courtiersServices
                .FilterAgencesAsync(
                    dto,
                    request.GroupementId,
                    cancellationToken);

            return liste;
        }
    }
}
