using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class FiltrerAgenceCoordonneesPostalesQuery : IRequest<List<AgenceCoordonneesPostales>>
{
    public required AgenceCoordonneesPostalesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceCoordonneesPostalesQuery, List<AgenceCoordonneesPostales>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceCoordonneesPostales>> Handle(FiltrerAgenceCoordonneesPostalesQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostalesFiltre dto = request.Filtre;

            List<AgenceCoordonneesPostales> liste = await _courtiersServices
                .FilterAgenceCoordonneesPostalesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}