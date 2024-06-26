using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RestaurerInterlocuteurCascadeCommand : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }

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
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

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

                // Restauration des coordonnées postales associées
                FiltrerInterlocuteurCoordonneesPostalesQuery filtrerCoordonneesPostalesQuery = new FiltrerInterlocuteurCoordonneesPostalesQuery()
                {
                    Filtre =
                    new InterlocuteurCoordonneesPostalesFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureSupprime = true,
                        InclureNonActif = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<InterlocuteurCoordonneesPostales> coordonneesPostalesListe = await _mediator.Send(filtrerCoordonneesPostalesQuery, cancellationToken);

                foreach (InterlocuteurCoordonneesPostales coordonnees in coordonneesPostalesListe)
                {
                    RestaurerInterlocuteurCoordonneesPostalesCommand restaurerCoordonneesPostalesCommande = new RestaurerInterlocuteurCoordonneesPostalesCommand() { CoordonneesPostalesId = coordonnees.Id };
                    _ = await _mediator.Send(restaurerCoordonneesPostalesCommande, cancellationToken);
                }

                // Restauration de l'interlocuteur
                RestaurerInterlocuteurCommand restaurerInterlocuteurCommande = new RestaurerInterlocuteurCommand() { Id = request.Id };
                Interlocuteur interlocuteur = await _mediator.Send(restaurerInterlocuteurCommande, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return interlocuteur;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}