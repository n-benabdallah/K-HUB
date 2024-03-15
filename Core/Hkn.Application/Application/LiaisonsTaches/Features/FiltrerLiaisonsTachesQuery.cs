using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Domain.Modules.Taches.Enums;
using MediatR;

namespace Hkn.Application.Application.LiaisonsTaches.Features;
public class FiltrerLiaisonsTachesQuery : IRequest<List<LiaisonTache>>
{
    public required LiaisonTacheFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiaisonsTachesQuery, List<LiaisonTache>>
    {
        private readonly ILiaisonsTachesService _liaisonsTachesServices;

        public Handler(ILiaisonsTachesService liaisonsTachesService)
        {
            _liaisonsTachesServices = liaisonsTachesService;
        }

        public async Task<List<LiaisonTache>> Handle(FiltrerLiaisonsTachesQuery request, CancellationToken cancellationToken)
        {
            LiaisonTacheFiltre dto = request.Filtre;
            

            List<LiaisonTache> liste = await _liaisonsTachesServices
                .FilterLiaisonsTachesAsync(
                    dto,
                    cancellationToken);


            List<LiaisonTache> listeFinale = _liaisonsTachesServices
                .FiltrerLiaisonsAvecTaches(
                    liste,
                    request.Filtre.TacheFiltre,
                    cancellationToken);



            return listeFinale;
        }
    }
}
