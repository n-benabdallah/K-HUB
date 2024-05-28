using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerCoordonneesPostalesQuery : IRequest<List<AgenceCoordonneesPostales>>
{
    public required AgenceCoordonneesPostalesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerCoordonneesPostalesQuery, List<AgenceCoordonneesPostales>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceCoordonneesPostales>> Handle(FiltrerCoordonneesPostalesQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostalesFiltre dto = request.Filtre;

            List<AgenceCoordonneesPostales> liste = await _courtiersServices
                .FilterCoordonneesPostalesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}