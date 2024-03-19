using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class AffecterTacheCommand : IRequest<Tache>
{
    public required Guid TacheId { get; set; }
    public required Guid PersonneAffecteeId { get; set; }

    private class Handler : IRequestHandler<AffecterTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiaisonsTachesService liaisonsTachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _liaisonsTachesServices = liaisonsTachesService;
            _context = context;
        }

        public async Task<Tache> Handle(AffecterTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.TacheId, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(liaison.ExterneSystemeId, cancellationToken);

            dto.PersonneAffecteeId = request.PersonneAffecteeId;

            Tache tache = await _tachesServices
                .UpdateTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
