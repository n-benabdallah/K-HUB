using Hkn.Application.Application.LiaisonsTaches.Features;
using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Application.LiaisonsTaches.Services;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsTaches.Features;
public class RecupererLiaisonTacheIdQuery : IRequest<LiaisonTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonTacheIdQuery, LiaisonTache>
    {
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly ITachesService _tachesServices;


        public Handler(ILiaisonsTachesService liaisonsTachesService, ITachesService tachesServices)
        {
            _liaisonsTachesServices = liaisonsTachesService;
            _tachesServices = tachesServices;
        }

        public async Task<LiaisonTache> Handle(RecupererLiaisonTacheIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Id, cancellationToken);

            liaison.Tache = await _tachesServices.GetTacheIdAsync(liaison.ExterneSystemeId, cancellationToken);

            return liaison;
        }
    }
}
