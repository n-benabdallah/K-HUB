using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RestituerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestituerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService notesService, IHokenDbContext context)
        {
            _tachesServices = notesService;
            _context = context;
        }

        public async Task<Tache> Handle(RestituerTacheCommand request, CancellationToken cancellationToken)
        {
            Tache dto = await _tachesServices.GetTacheIdAsync(request.Id, cancellationToken);

            Tache tache = await _tachesServices
                .RestoreTacheAsync(
                    dto,
                    cancellationToken);

            return tache;
        }
    }
}
