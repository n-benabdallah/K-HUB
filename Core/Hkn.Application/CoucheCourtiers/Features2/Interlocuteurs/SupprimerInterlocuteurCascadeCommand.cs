using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.EntityFrameworkCore.Storage;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class SupprimerInterlocuteurCascadeCommand : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();
    public IDbContextTransaction? TransactionEnCours { get; set; }

    private class Handler : IRequestHandler<SupprimerInterlocuteurCascadeCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Interlocuteur> Handle(SupprimerInterlocuteurCascadeCommand request, CancellationToken cancellationToken)
        {
            IDbContextTransaction? transaction = request.TransactionEnCours;

            if (transaction == null)
                transaction = await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Suppression des emails associés
                FiltrerInterlocuteurEmailsQuery filtrerEmailsQuery = new FiltrerInterlocuteurEmailsQuery()
                {
                    Filtre =
                    new InterlocuteurEmailFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureSupprime = false
                    }
                };

                List<InterlocuteurEmail> emailsListe = await _mediator.Send(filtrerEmailsQuery, cancellationToken);

                foreach (InterlocuteurEmail telephone in emailsListe)
                {
                    SupprimerInterlocuteurEmailCommand supprimerEmailsCommande = new SupprimerInterlocuteurEmailCommand() { EmailId = telephone.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerEmailsCommande, cancellationToken);
                }

                // Suppression des téléphones associés
                FiltrerInterlocuteurTelephonesQuery filtrerTelephonesQuery = new FiltrerInterlocuteurTelephonesQuery()
                {
                    Filtre =
                    new InterlocuteurTelephoneFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureSupprime = false
                    }
                };

                List<InterlocuteurTelephone> telephonesListe = await _mediator.Send(filtrerTelephonesQuery, cancellationToken);

                foreach (InterlocuteurTelephone telephone in telephonesListe)
                {
                    SupprimerInterlocuteurTelephoneCommand supprimerTelephonesCommande = new SupprimerInterlocuteurTelephoneCommand() { TelephoneId = telephone.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerTelephonesCommande, cancellationToken);
                }
                
                // Restauration de l'interlocuteur
                SupprimerInterlocuteurCommand supprimerInterlocuteurCommande = new SupprimerInterlocuteurCommand() { Id = request.Id, SuppressionToken = request.SuppressionToken };
                Interlocuteur interlocuteur = await _mediator.Send(supprimerInterlocuteurCommande, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                if (request.TransactionEnCours == null)
                    await transaction.CommitAsync(cancellationToken);
             
                return interlocuteur;
            }
            catch (Exception ex)
            {
                if (request.TransactionEnCours == null)
                    await transaction.RollbackAsync(cancellationToken); 
                else
                    await request.TransactionEnCours.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}