using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class FiltrerInterlocuteurCoordonneesPostalesQuery : IRequest<List<InterlocuteurCoordonneesPostales>>
{
    public required InterlocuteurCoordonneesPostalesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerInterlocuteurCoordonneesPostalesQuery, List<InterlocuteurCoordonneesPostales>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<InterlocuteurCoordonneesPostales>> Handle(FiltrerInterlocuteurCoordonneesPostalesQuery request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostalesFiltre dto = request.Filtre;

            List<InterlocuteurCoordonneesPostales> liste = await _courtiersServices
                .FilterInterlocuteurCoordonneesPostalesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}