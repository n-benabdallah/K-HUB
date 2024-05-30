using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerAgenceCascadeCommand : IRequest<Agence>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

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
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await _context.DatabaseFacade.BeginTransactionAsync(cancellationToken);

            try
            {
                FiltrerCoordonneesBancairesQuery filtrerCoordonneesBancairesQuery = new FiltrerCoordonneesBancairesQuery()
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
                    SupprimerCoordonneesBancairesCommand supprimerCoordonneesBancairesCommande = new SupprimerCoordonneesBancairesCommand() { CoordoonneesBancairesId = coordonnee.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerCoordonneesBancairesCommande, cancellationToken);
                }

                FiltrerCoordonneesPostalesQuery filtrerCoordonneesPostalesQuery = new FiltrerCoordonneesPostalesQuery()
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
                    SupprimerCoordonneesPostalesCommand supprimerCoordonneesPostalesCommande = new SupprimerCoordonneesPostalesCommand() { CoordoonneesPostalesId = coordonnee.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerCoordonneesPostalesCommande, cancellationToken);
                }

                FiltrerEmailsQuery filtrerEmailsQuery = new FiltrerEmailsQuery()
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
                    SupprimerEmailCommand supprimerEmailsCommande = new SupprimerEmailCommand() { EmailId = telephone.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerEmailsCommande, cancellationToken);
                }

                FiltrerTelephonesQuery filtrerTelephonesQuery = new FiltrerTelephonesQuery()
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
                    SupprimerTelephoneCommand supprimerTelephonesCommande = new SupprimerTelephoneCommand() { TelephoneId = telephone.Id, SuppressionToken = request.SuppressionToken };
                    _ = await _mediator.Send(supprimerTelephonesCommande, cancellationToken);
                }

                SupprimerAgenceCommand supprimerAgenceCommande = new SupprimerAgenceCommand() { Id = request.Id, SuppressionToken = request.SuppressionToken };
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