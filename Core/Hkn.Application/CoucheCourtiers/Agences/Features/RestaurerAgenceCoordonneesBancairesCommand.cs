using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerAgenceCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordonneesBancairesId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(RestaurerAgenceCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires coordonneesBancaires = await _courtiersServices
                .GetAgenceCoordonneesBancairesByIdAsync(
                    request.CoordonneesBancairesId,
                    cancellationToken
                );

            Agence agence = await _courtiersServices
                .GetAgenceByIdAsync(
                    coordonneesBancaires.AgenceId,
                    cancellationToken
                );

            if (agence.EstSupprime && agence.SuppressionToken != coordonneesBancaires.SuppressionToken)
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (agence.CoordonneesBancaires == null)
            {
                throw new Exception("Les coordonnées bancaires de l'agence n'ont pas été retrouvées");
            }

            AgenceCoordonneesBancaires? compteEquivalent = agence.CoordonneesBancaires.FirstOrDefault(e => e.EstActif && e.Type == coordonneesBancaires.Type && e.EstSupprime == false);

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .SoftRestoreAgenceCoordonneesBancairesAsync(
                    request.CoordonneesBancairesId,
                    cancellationToken);

            if (compteEquivalent != null)
            {
                _ = await _courtiersServices
                .DeactivateAgenceCoordonneesBancairesAsync(
                    request.CoordonneesBancairesId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}