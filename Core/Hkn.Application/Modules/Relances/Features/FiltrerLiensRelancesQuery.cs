using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class FiltrerLiensRelancesQuery : IRequest<List<LienRelance>>
{
    public required LienRelanceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiensRelancesQuery, List<LienRelance>>
    {
        private readonly ILiensRelancesService _liensRelancesServices;

        public Handler(ILiensRelancesService liensRelancesService)
        {
            _liensRelancesServices = liensRelancesService;
        }

        public async Task<List<LienRelance>> Handle(FiltrerLiensRelancesQuery request, CancellationToken cancellationToken)
        {
            LienRelanceFiltre dto = request.Filtre;

            List<LienRelance> liste = await _liensRelancesServices
                .FilterLiensRelancesAsync(
                    dto,
                    cancellationToken);

            List<LienRelance> listeFinale = _liensRelancesServices
                .FiltrerLiensAvecRelances(
                    liste,
                    request.Filtre.RelanceFiltre,
                    cancellationToken);

            return listeFinale;
        }
    }
}
