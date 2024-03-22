using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class FiltrerLiaisonsRelancesQuery : IRequest<List<LiaisonRelance>>
{
    public required LiaisonRelanceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiaisonsRelancesQuery, List<LiaisonRelance>>
    {
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;

        public Handler(ILiaisonsRelancesService liaisonsRelancesService)
        {
            _liaisonsRelancesServices = liaisonsRelancesService;
        }

        public async Task<List<LiaisonRelance>> Handle(FiltrerLiaisonsRelancesQuery request, CancellationToken cancellationToken)
        {
            LiaisonRelanceFiltre dto = request.Filtre;

            List<LiaisonRelance> liste = await _liaisonsRelancesServices
                .FilterLiaisonsRelancesAsync(
                    dto,
                    cancellationToken);

            List<LiaisonRelance> listeFinale = _liaisonsRelancesServices
                .FiltrerLiaisonsAvecRelances(
                    liste,
                    request.Filtre.RelanceFiltre,
                    cancellationToken);

            return listeFinale;
        }
    }
}
