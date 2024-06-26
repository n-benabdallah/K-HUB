using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class DesactiverInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<DesactiverInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(DesactiverInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonneesPostales = await _courtiersServices
                 .GetInterlocuteurCoordonneesPostalesByIdAsync(
                     request.CoordonneesPostalesId,
                     cancellationToken
                 );

            if (coordonneesPostales.Interlocuteur != null && coordonneesPostales.Interlocuteur.EstSupprime)
            {
                throw new ArgumentException("L'interlocuteur a été supprimé");
            }

            if (coordonneesPostales.Interlocuteur != null && coordonneesPostales.Interlocuteur.Statut == InterlocuteurStatut.Inactif)
            {
                throw new ArgumentException("L'interlocuteur a été désactivé");
            }

            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                .DeactivateInterlocuteurCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}