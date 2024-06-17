using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheByIdQuery : IRequest<LienTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererTacheByIdQuery, LienTache>
    {
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly ITachesService _tachesServices;

        public Handler(ILiensTachesService liensTachesService, ITachesService tachesServices, ILiensNotesService liensNotesServices)
        {
            _liensTachesServices = liensTachesService;
            _liensNotesServices = liensNotesServices;
            _tachesServices = tachesServices;
        }

        public async Task<LienTache> Handle(RecupererTacheByIdQuery request, CancellationToken cancellationToken)
        {
            LienTache lien = await _liensTachesServices.GetLienTacheByIdAsync(request.Id, cancellationToken);
            lien.Tache = await _tachesServices.GetTacheByIdAsync(lien.ModuleId, cancellationToken);
            lien.LiensNotes = await _liensNotesServices.GetLiensNotesByCoucheMetierAsync(lien.Tache.Id, LienNoteCoucheMetier.Tache, cancellationToken);

            return lien;
        }
    }
}
