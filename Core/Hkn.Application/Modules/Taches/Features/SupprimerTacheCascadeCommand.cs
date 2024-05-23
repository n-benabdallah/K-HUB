using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class SupprimerTacheCascadeCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerTacheCascadeCommand, Tache>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Tache> Handle(SupprimerTacheCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Suppression des notes associées
                FiltrerLiensNotesQuery filtrerNotesQuery = new FiltrerLiensNotesQuery()
                {
                    Filtre =
                    new LienNoteFiltre()
                    {
                        CoucheMetier = LienNoteCoucheMetier.Tache,
                        CoucheMetierId = request.Id,
                        NoteFiltre = new NoteFiltre() { InclureSupprime = false }
                    }
                };
                List<LienNote> liensListe = await _mediator.Send(filtrerNotesQuery, cancellationToken);

                foreach (LienNote lienNote in liensListe)
                {
                    SupprimerNoteCommand supprimerNoteCommande = new SupprimerNoteCommand() { Id = lienNote.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerNoteCommande, cancellationToken);
                }

                SupprimerTacheCommand supprimerTacheCommande = new SupprimerTacheCommand() { Id = request.Id, SuppressionToken = request.SuppressionToken };
                Tache tache = await _mediator.Send(supprimerTacheCommande, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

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
