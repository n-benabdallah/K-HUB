using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class SupprimerInterlocuteurCascadeCommand : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }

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
            Guid suppressionToken = Guid.NewGuid();

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                // Suppression des coordonnées postales associées
                FiltrerInterlocuteurCoordonneesPostalesQuery filtrerCoordonneesPostalesQuery = new FiltrerInterlocuteurCoordonneesPostalesQuery()
                {
                    Filtre =
                    new InterlocuteurCoordonneesPostalesFiltre()
                    {
                        InterlocuteurId = request.Id,
                        InclureNonActif = true,
                        InclureSupprime = false
                    }
                };

                List<InterlocuteurCoordonneesPostales> coordonneesPostalesListe = await _mediator.Send(filtrerCoordonneesPostalesQuery, cancellationToken);

                foreach (InterlocuteurCoordonneesPostales coordonnee in coordonneesPostalesListe)
                {
                    SupprimerInterlocuteurCoordonneesPostalesCommand supprimerCoordonneesPostalesCommande = new SupprimerInterlocuteurCoordonneesPostalesCommand() { CoordoonneesPostalesId = coordonnee.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerCoordonneesPostalesCommande, cancellationToken);
                }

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
                    SupprimerInterlocuteurEmailCommand supprimerEmailsCommande = new SupprimerInterlocuteurEmailCommand() { EmailId = telephone.Id, SuppressionToken = suppressionToken };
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
                    SupprimerInterlocuteurTelephoneCommand supprimerTelephonesCommande = new SupprimerInterlocuteurTelephoneCommand() { TelephoneId = telephone.Id, SuppressionToken = suppressionToken };
                    _ = await _mediator.Send(supprimerTelephonesCommande, cancellationToken);
                }
                
                // Restauration de l'interlocuteur
                SupprimerInterlocuteurCommand supprimerInterlocuteurCommande = new SupprimerInterlocuteurCommand() { Id = request.Id, SuppressionToken = suppressionToken };
                Interlocuteur interlocuteur = await _mediator.Send(supprimerInterlocuteurCommande, cancellationToken);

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