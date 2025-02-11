using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class FiltrerGroupements_AgencesQuery : IRequest<List<Groupement_Agence>>
{
    public required Groupement_AgenceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerGroupements_AgencesQuery, List<Groupement_Agence>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<Groupement_Agence>> Handle(FiltrerGroupements_AgencesQuery request, CancellationToken cancellationToken)
        {
            Groupement_AgenceFiltre? dto = request.Filtre;

            List<Groupement_Agence> liste = await _courtiersServices
                .FilterGroupements_AgencesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
