using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class SupprimerEcheanceCascadeCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<SupprimerEcheanceCascadeCommand, Echeance>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Echeance> Handle(SupprimerEcheanceCascadeCommand request, CancellationToken cancellationToken)
        {
            Guid suppressionToken = Guid.NewGuid();

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Suppression des quittances associées
                FiltrerQuittancesQuery filtrerQuittancesQuery = new FiltrerQuittancesQuery()
                {
                    Filtre =
                    new QuittanceFiltre()
                    {
                        EcheanceId = request.EcheanceId,
                        InclureSupprime = false
                    }
                };

                List<Quittance> quittancesListe = await _mediator.Send(filtrerQuittancesQuery, cancellationToken);

                foreach (Quittance quittance in quittancesListe)
                {
                    SupprimerQuittanceCommand supprimerQuittancesCommande = new SupprimerQuittanceCommand() { QuittanceId = quittance.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerQuittancesCommande, cancellationToken);
                }

                // Suppression de l'échéance
                SupprimerEcheanceCommand supprimerEcheanceCommande = new SupprimerEcheanceCommand() { EcheanceId = request.EcheanceId, SuppressionToken = suppressionToken };
                Echeance echeance = await _mediator.Send(supprimerEcheanceCommande, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}