using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RestaurerAgenceCascadeCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceCascadeCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Agence> Handle(RestaurerAgenceCascadeCommand request, CancellationToken cancellationToken)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                RecupererAgenceSuppressionTokenQuery recupererTokenQuery = new RecupererAgenceSuppressionTokenQuery() { Id = request.Id };
                Guid? suppressionToken = await _mediator.Send(recupererTokenQuery, cancellationToken);

                // Restauration des emails associés
                FiltrerAgenceEmailsQuery filtrerEmailsQuery = new FiltrerAgenceEmailsQuery()
                {
                    Filtre =
                    new AgenceEmailFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<AgenceEmail> emailsListe = await _mediator.Send(filtrerEmailsQuery, cancellationToken);

                foreach (AgenceEmail email in emailsListe)
                {
                    RestaurerAgenceEmailCommand restaurerEmailCommande = new RestaurerAgenceEmailCommand() { EmailId = email.Id };
                    _ = await _mediator.Send(restaurerEmailCommande, cancellationToken);
                }

                // Restauration des téléphones associés
                FiltrerAgenceTelephonesQuery filtrerTelephonesQuery = new FiltrerAgenceTelephonesQuery()
                {
                    Filtre =
                    new AgenceTelephoneFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<AgenceTelephone> telephonesListe = await _mediator.Send(filtrerTelephonesQuery, cancellationToken);

                foreach (AgenceTelephone telephone in telephonesListe)
                {
                    RestaurerAgenceTelephoneCommand restaurerTelephoneCommande = new RestaurerAgenceTelephoneCommand() { TelephoneId = telephone.Id };
                    _ = await _mediator.Send(restaurerTelephoneCommande, cancellationToken);
                }

                // Restauration des coordonnées bancaires associées
                FiltrerAgenceCoordonneesBancairesQuery filtrerCoordonneesBancairesQuery = new FiltrerAgenceCoordonneesBancairesQuery()
                {
                    Filtre =
                    new AgenceCoordonneesBancairesFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = true,
                        InclureNonActif = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<AgenceCoordonneesBancaires> coordonneesBancairesListe = await _mediator.Send(filtrerCoordonneesBancairesQuery, cancellationToken);

                foreach (AgenceCoordonneesBancaires coordonnees in coordonneesBancairesListe)
                {
                    RestaurerAgenceCoordonneesBancairesCommand restaurerCoordonneesBancairesCommande = new RestaurerAgenceCoordonneesBancairesCommand() { CoordonneesBancairesId = coordonnees.Id };
                    _ = await _mediator.Send(restaurerCoordonneesBancairesCommande, cancellationToken);
                }

                // Restauration des coordonnées postales associées
                FiltrerAgenceCoordonneesPostalesQuery filtrerCoordonneesPostalesQuery = new FiltrerAgenceCoordonneesPostalesQuery()
                {
                    Filtre =
                    new AgenceCoordonneesPostalesFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = true,
                        InclureNonActif = true,
                        SuppressionToken = suppressionToken
                    }
                };
                List<AgenceCoordonneesPostales> coordonneesPostalesListe = await _mediator.Send(filtrerCoordonneesPostalesQuery, cancellationToken);

                foreach (AgenceCoordonneesPostales coordonnees in coordonneesPostalesListe)
                {
                    RestaurerAgenceCoordonneesPostalesCommand restaurerCoordonneesPostalesCommande = new RestaurerAgenceCoordonneesPostalesCommand() { CoordonneesPostalesId = coordonnees.Id };
                    _ = await _mediator.Send(restaurerCoordonneesPostalesCommande, cancellationToken);
                }

                // Restauration des interlocuteurs associés
                FiltrerInterlocuteursQuery filtrerInterlocuteursQuery = new FiltrerInterlocuteursQuery()
                {
                    Filtre =
                    new InterlocuteurFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = true,
                        SuppressionToken = suppressionToken
                    }
                };

                List<Interlocuteur> interlocuteursListe = await _mediator.Send(filtrerInterlocuteursQuery, cancellationToken);

                foreach (Interlocuteur interlocuteur in interlocuteursListe)
                {
                    RestaurerInterlocuteurCascadeCommand restaurerInterlocuteurCommande = new RestaurerInterlocuteurCascadeCommand() { Id = interlocuteur.Id, TransactionEnCours = transaction };
                    _ = await _mediator.Send(restaurerInterlocuteurCommande, cancellationToken);
                }

                // Restauration de l'agence
                RestaurerAgenceCommand restaurerAgenceCommande = new RestaurerAgenceCommand() { Id = request.Id };
                Agence agence = await _mediator.Send(restaurerAgenceCommande, cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return agence;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}