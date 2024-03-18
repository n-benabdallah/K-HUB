using Hkn.Application.Modules.LiaisonsTaches.Taches.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Features;
public class FiltrerTachesQuery : IRequest<List<Tache>>
{
    public required TacheFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerTachesQuery, List<Tache>>
    {
        private readonly ITachesService _tachesServices;

        public Handler(ITachesService tachesService)
        {
            _tachesServices = tachesService;
        }

        public async Task<List<Tache>> Handle(FiltrerTachesQuery request, CancellationToken cancellationToken)
        {
            TacheFiltre dto = request.Filtre;

            List<Tache> liste = await _tachesServices
                .FilterTachesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }

    }
}
