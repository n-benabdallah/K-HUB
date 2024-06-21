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
        private readonly ILiensTachesService _liensTachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiensTachesService liensTachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _liensTachesServices = liensTachesService;
            _context = context;
        }

        public async Task<Tache> Handle(AffecterTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lien = await _liensTachesServices.GetLienTacheByIdAsync(request.TacheId, cancellationToken);

            Tache dto = await _tachesServices.GetTacheByIdAsync(lien.ModuleId, cancellationToken);

            dto.PersonneAffecteeId = request.PersonneAffecteeId;
            dto.AffectationDate = DateTime.Now;

            Tache tache = await _tachesServices
                .UpdateTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
