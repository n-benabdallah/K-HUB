using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RestaurerTacheCascadeCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerTacheCascadeCommand, Tache>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Tache> Handle(RestaurerTacheCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RecupererLienTacheSuppressionTokenQuery recupererTokenQuery = new RecupererLienTacheSuppressionTokenQuery() { Id = request.Id };
                Guid? suppressionToken = await _mediator.Send(recupererTokenQuery, cancellationToken);

                // Récupération des notes associées
                FiltrerLiensNotesQuery filtrerNotesQuery = new FiltrerLiensNotesQuery() 
                { 
                    Filtre = 
                    new LienNoteFiltre()
                    {
                        CoucheMetier = LienNoteCoucheMetier.Tache,
                        CoucheMetierId = request.Id,
                        SuppressionToken = suppressionToken
                    }
                };
                List<LienNote> liensListe = await _mediator.Send(filtrerNotesQuery, cancellationToken);

                foreach (LienNote lienNote in liensListe)
                {
                    RestaurerNoteCommand restaurerNoteCommande = new RestaurerNoteCommand() { Id = lienNote.Id };
                    _ = await _mediator.Send(restaurerNoteCommande, cancellationToken);
                }

                RestaurerTacheCommand restaurerTacheCommande = new RestaurerTacheCommand() { Id = request.Id };
                Tache tache = await _mediator.Send(restaurerTacheCommande, cancellationToken);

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
