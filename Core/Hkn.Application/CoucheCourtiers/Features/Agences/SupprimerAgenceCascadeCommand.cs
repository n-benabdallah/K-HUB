using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class SupprimerAgenceCascadeCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerAgenceCascadeCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IHokenDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Agence> Handle(SupprimerAgenceCascadeCommand request, CancellationToken cancellationToken)
        {
            Guid suppressionToken = Guid.NewGuid();

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Suppression des coordonnées bancaires associées
                FiltrerAgenceCoordonneesBancairesQuery filtrerCoordonneesBancairesQuery = new FiltrerAgenceCoordonneesBancairesQuery()
                {
                    Filtre =
                    new AgenceCoordonneesBancairesFiltre()
                    {
                        AgenceId = request.Id,
                        InclureNonActif = true,
                        InclureSupprime = false
                    }
                };

                List<AgenceCoordonneesBancaires> coordonneesBancairesListe = await _mediator.Send(filtrerCoordonneesBancairesQuery, cancellationToken);

                foreach (AgenceCoordonneesBancaires coordonnee in coordonneesBancairesListe)
                {
                    SupprimerAgenceCoordonneesBancairesCommand supprimerCoordonneesBancairesCommande = new SupprimerAgenceCoordonneesBancairesCommand() { CoordoonneesBancairesId = coordonnee.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerCoordonneesBancairesCommande, cancellationToken);
                }

                // Suppression des coordonnées postales associées
                FiltrerAgenceCoordonneesPostalesQuery filtrerCoordonneesPostalesQuery = new FiltrerAgenceCoordonneesPostalesQuery()
                {
                    Filtre =
                    new AgenceCoordonneesPostalesFiltre()
                    {
                        AgenceId = request.Id,
                        InclureNonActif = true,
                        InclureSupprime = false
                    }
                };

                List<AgenceCoordonneesPostales> coordonneesPostalesListe = await _mediator.Send(filtrerCoordonneesPostalesQuery, cancellationToken);

                foreach (AgenceCoordonneesPostales coordonnee in coordonneesPostalesListe)
                {
                    SupprimerAgenceCoordonneesPostalesCommand supprimerCoordonneesPostalesCommande = new SupprimerAgenceCoordonneesPostalesCommand() { CoordoonneesPostalesId = coordonnee.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerCoordonneesPostalesCommande, cancellationToken);
                }

                // Suppression des emails associés
                FiltrerAgenceEmailsQuery filtrerEmailsQuery = new FiltrerAgenceEmailsQuery()
                {
                    Filtre =
                    new AgenceEmailFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = false
                    }
                };

                List<AgenceEmail> emailsListe = await _mediator.Send(filtrerEmailsQuery, cancellationToken);

                foreach (AgenceEmail telephone in emailsListe)
                {
                    SupprimerAgenceEmailCommand supprimerEmailsCommande = new SupprimerAgenceEmailCommand() { EmailId = telephone.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerEmailsCommande, cancellationToken);
                }

                // Suppression des téléphones associés
                FiltrerAgenceTelephonesQuery filtrerTelephonesQuery = new FiltrerAgenceTelephonesQuery()
                {
                    Filtre =
                    new AgenceTelephoneFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = false
                    }
                };

                List<AgenceTelephone> telephonesListe = await _mediator.Send(filtrerTelephonesQuery, cancellationToken);

                foreach (AgenceTelephone telephone in telephonesListe)
                {
                    SupprimerAgenceTelephoneCommand supprimerTelephonesCommande = new SupprimerAgenceTelephoneCommand() { TelephoneId = telephone.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerTelephonesCommande, cancellationToken);
                }

                // Suppression des interlocuteurs associés
                FiltrerInterlocuteursQuery filtrerInterlocuteursQuery = new FiltrerInterlocuteursQuery()
                {
                    Filtre =
                    new InterlocuteurFiltre()
                    {
                        AgenceId = request.Id,
                        InclureSupprime = false
                    }
                };

                List<Interlocuteur> interlocuteursListe = await _mediator.Send(filtrerInterlocuteursQuery, cancellationToken);

                foreach (Interlocuteur interlocuteur in interlocuteursListe)
                {
                    SupprimerInterlocuteurCascadeCommand supprimerInterlocuteurCommande = new SupprimerInterlocuteurCascadeCommand() { Id = interlocuteur.Id, SuppressionToken = suppressionToken, TransactionEnCours = transaction };
                    _ = await _mediator.Send(supprimerInterlocuteurCommande, cancellationToken);
                }

                // Restauration de l'agence
                SupprimerAgenceCommand supprimerAgenceCommande = new SupprimerAgenceCommand() { Id = request.Id, SuppressionToken = suppressionToken };
                Agence agence = await _mediator.Send(supprimerAgenceCommande, cancellationToken);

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