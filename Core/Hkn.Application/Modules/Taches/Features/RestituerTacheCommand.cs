using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RestituerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestituerTacheCommand, Tache>
    {
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ITachesService _tachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiensNotesService liensNotesService, ILiensTachesService liensTachesServices, IMediator mediator)
        {
            _tachesServices = tachesService;
            _liensNotesServices = liensNotesService;
            _context = context;
            _liensTachesServices = liensTachesServices;
            _mediator = mediator;
        }

        public async Task<Tache> Handle(RestituerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheIdAsync(request.Id, cancellationToken);

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Récupération des notes associées
                List<LienNote> liensListe = await _liensNotesServices.FilterLiensNotesAsync(
                    new LienNoteFiltre() {
                        CoucheMetier = LienNoteCoucheMetier.Tache, 
                        CoucheMetierId = request.Id,
                        NoteFiltre = new NoteFiltre() { InclureSupprime = false }
                    });

                foreach (LienNote lienNote in liensListe)
                {
                    RestituerNoteCommand restituerCommande = new RestituerNoteCommand() { Id = lienNote.Id };
                    _ = await _mediator.Send(restituerCommande, cancellationToken);
                }

                Tache dto = await _tachesServices.GetTacheIdAsync(lienTache.ModuleId, cancellationToken);

                Tache tache = await _tachesServices
                    .RestoreTacheAsync(
                        dto,
                        cancellationToken);

                _ = await _liensTachesServices
                    .RestoreLienTacheAsync(
                        lienTache,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return tache;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}
