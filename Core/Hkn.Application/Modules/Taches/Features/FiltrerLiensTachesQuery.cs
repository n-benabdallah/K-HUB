using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class FiltrerLiensTachesQuery : IRequest<List<LienTache>>
{
    public required LienTacheFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiensTachesQuery, List<LienTache>>
    {
        private readonly ILiensTachesService _liensTachesServices;

        public Handler(ILiensTachesService liensTachesService)
        {
            _liensTachesServices = liensTachesService;
        }

        public async Task<List<LienTache>> Handle(FiltrerLiensTachesQuery request, CancellationToken cancellationToken)
        {
            LienTacheFiltre dto = request.Filtre;

            List<LienTache> liste = await _liensTachesServices
                .FilterLiensTachesAsync(
                    dto,
                    cancellationToken);

            List<LienTache> listeFinale = _liensTachesServices
                .FiltrerLiensAvecTaches(
                    liste,
                    request.Filtre.TacheFiltre,
            cancellationToken);

            return listeFinale;
        }
    }
}
