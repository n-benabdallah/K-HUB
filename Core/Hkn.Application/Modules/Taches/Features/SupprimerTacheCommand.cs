using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class SupprimerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(ITachesService tachesService, ILiensTachesService liensTachesService, IHokenDbContext context, ILiensNotesService liensNotesService, IMediator mediator)
        {
            _tachesServices = tachesService;
            _liensTachesServices = liensTachesService;
            _liensNotesServices = liensNotesService;
            _context = context;
            _mediator = mediator;
    }

        public async Task<Tache> Handle(SupprimerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(lienTache.ModuleId, cancellationToken);

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                Tache tache = await _tachesServices
                    .DeleteTacheAsync(
                        dto,
                        cancellationToken);

                _ = await _liensTachesServices
                    .DeleteLienTacheAsync(
                        lienTache,
                        cancellationToken);

                // Suppression des notes associées
                List<LienNote> liensListe = await _liensNotesServices.FilterLiensNotesAsync(
                    new LienNoteFiltre()
                    {
                        CoucheMetier = LienNoteCoucheMetier.Tache,
                        CoucheMetierId = request.Id,
                        NoteFiltre = new NoteFiltre() { InclureSupprime = false }
                    });

                foreach (LienNote lienNote in liensListe)
                {
                    SupprimerNoteCommand supprimerCommande = new SupprimerNoteCommand() { Id = lienNote.Id };
                    _ = await _mediator.Send(supprimerCommande, cancellationToken);
                }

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
