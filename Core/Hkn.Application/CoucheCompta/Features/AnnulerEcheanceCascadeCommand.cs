using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class AnnulerEcheanceCascadeCommand : IRequest<Echeance>
{
    public required Guid EcheanceId { get; set; }

    private class Handler : IRequestHandler<AnnulerEcheanceCascadeCommand, Echeance>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Echeance> Handle(AnnulerEcheanceCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Récupération des quittances associées
                FiltrerQuittancesQuery filtrerQuittancesQuery = new FiltrerQuittancesQuery()
                {
                    Filtre = new QuittanceFiltre()
                        {
                            EcheanceId = request.EcheanceId,
                            InclureSupprime = false
                        }
                };

                List<Quittance> quittancesListe = await _mediator.Send(filtrerQuittancesQuery, cancellationToken);

                foreach (Quittance quittance in quittancesListe)
                {
                    AnnulerQuittanceCommand annulerQuittancesCommande = new AnnulerQuittanceCommand() { QuittanceId = quittance.Id };
                    _ = await _mediator.Send(annulerQuittancesCommande, cancellationToken);
                }

                // Annulation de l'échéance
                AnnulerEcheanceCommand annulerEcheanceCommande = new AnnulerEcheanceCommand() { EcheanceId = request.EcheanceId };
                Echeance echeance = await _mediator.Send(annulerEcheanceCommande, cancellationToken);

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