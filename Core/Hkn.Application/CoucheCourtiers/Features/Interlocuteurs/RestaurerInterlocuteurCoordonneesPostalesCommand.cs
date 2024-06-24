using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class RestaurerInterlocuteurCoordonneesPostalesCommand : IRequest<InterlocuteurCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RestaurerInterlocuteurCoordonneesPostalesCommand, InterlocuteurCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurCoordonneesPostales> Handle(RestaurerInterlocuteurCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurCoordonneesPostales coordonneesPostales = await _courtiersServices
                .GetInterlocuteurCoordonneesPostalesByIdAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken
                );

            Interlocuteur interlocuteur = await _courtiersServices
                .GetInterlocuteurByIdAsync(
                    coordonneesPostales.InterlocuteurId,
                    cancellationToken
                );

            if (interlocuteur.EstSupprime && interlocuteur.SuppressionToken != coordonneesPostales.SuppressionToken)
                throw new Exception("L'interlocuteur a été supprimée");

            if (interlocuteur.CoordonneesPostales == null)
                throw new Exception("Les coordonnées bancaires de l'interlocuteur n'ont pas été retrouvées");

            InterlocuteurCoordonneesPostales? compteEquivalent = interlocuteur.CoordonneesPostales.FirstOrDefault(e => e.EstActif && e.Type == coordonneesPostales.Type && e.EstSupprime == false);

            InterlocuteurCoordonneesPostales coordonnees = await _courtiersServices
                .SoftRestoreInterlocuteurCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);

            if (compteEquivalent != null)
            {
                _ = await _courtiersServices
                .DeactivateInterlocuteurCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}