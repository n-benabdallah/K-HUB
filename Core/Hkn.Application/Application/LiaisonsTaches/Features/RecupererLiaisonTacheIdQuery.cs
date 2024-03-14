using Hkn.Application.Application.LiaisonsTaches.Features;
using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Application.LiaisonsTaches.Services;
using MediatR;

namespace Hkn.Application.Application.LiaisonsTaches.Features;
public class RecupererLiaisonTacheIdQuery : IRequest<LiaisonTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonTacheIdQuery, LiaisonTache>
    {
        private readonly ILiaisonsTachesService _liaisonsTachesServices;

        public Handler(ILiaisonsTachesService liaisonsTachesService)
        {
            _liaisonsTachesServices = liaisonsTachesService;
        }

        public async Task<LiaisonTache> Handle(RecupererLiaisonTacheIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Id, cancellationToken);

            return liaison;
        }
    }
}
