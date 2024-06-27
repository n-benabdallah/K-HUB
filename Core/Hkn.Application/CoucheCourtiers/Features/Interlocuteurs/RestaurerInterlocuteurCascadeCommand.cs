using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;
using Microsoft.EntityFrameworkCore.Storage;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RestaurerInterlocuteurCascadeCommand : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();
    public IDbContextTransaction? TransactionEnCours { get; set; }

    private class Handler : IRequestHandler<RestaurerInterlocuteurCascadeCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Interlocuteur> Handle(RestaurerInterlocuteurCascadeCommand request, CancellationToken cancellationToken)
        {
            IDbContextTransaction? transaction = request.TransactionEnCours;

            if (transaction == null)
                transaction = await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RecupererInterlocuteurSuppressionTokenQuery recupererTokenQuery = new RecupererInterlocuteurSuppressionTokenQuery() { Id = request.Id };
                Guid? suppressionToken = await _mediator.Send(recupererTokenQuery, cancellationToken);

                // Restauration des emails associés
                FiltrerInterlocuteurEmailsQuery filtrerEmailsQuery = new FiltrerInterlocuteurEmailsQuery()
                {
                    Filtre =
                    new InterlocuteurEmailFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureSupprime = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<InterlocuteurEmail> emailsListe = await _mediator.Send(filtrerEmailsQuery, cancellationToken);

                foreach (InterlocuteurEmail email in emailsListe)
                {
                    RestaurerInterlocuteurEmailCommand restaurerEmailCommande = new RestaurerInterlocuteurEmailCommand() { EmailId = email.Id };
                    _ = await _mediator.Send(restaurerEmailCommande, cancellationToken);
                }

                // Restauration des téléphones associés
                FiltrerInterlocuteurTelephonesQuery filtrerTelephonesQuery = new FiltrerInterlocuteurTelephonesQuery()
                {
                    Filtre =
                    new InterlocuteurTelephoneFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureSupprime = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<InterlocuteurTelephone> telephonesListe = await _mediator.Send(filtrerTelephonesQuery, cancellationToken);

                foreach (InterlocuteurTelephone telephone in telephonesListe)
                {
                    RestaurerInterlocuteurTelephoneCommand restaurerTelephoneCommande = new RestaurerInterlocuteurTelephoneCommand() { TelephoneId = telephone.Id };
                    _ = await _mediator.Send(restaurerTelephoneCommande, cancellationToken);
                }

                // Restauration de l'interlocuteur
                RestaurerInterlocuteurCommand restaurerInterlocuteurCommande = new RestaurerInterlocuteurCommand() { Id = request.Id };
                Interlocuteur interlocuteur = await _mediator.Send(restaurerInterlocuteurCommande, cancellationToken);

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