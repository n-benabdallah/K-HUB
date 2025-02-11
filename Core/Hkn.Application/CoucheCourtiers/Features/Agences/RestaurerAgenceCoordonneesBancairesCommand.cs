using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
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

            // TODO : que faire si c'est bien supprimé en cascade mais restauration individuelle (agence ne va pas être restauré)
            // revoir le if
            if (agence.EstSupprime && agence.SuppressionToken != coordonneesBancaires.SuppressionToken)
                throw new Exception("L'agence a été supprimée");

            AgenceCoordonneesBancairesFiltre filtreCompteEquivalent = new AgenceCoordonneesBancairesFiltre()
            {
                AgenceId = coordonneesBancaires.AgenceId,
                InclureNonActif = false,
                Type = coordonneesBancaires.Type,
                InclureSupprime = false
            };

            List<AgenceCoordonneesBancaires>? comptesEquivalents = await _courtiersServices
                .FilterAgenceCoordonneesBancairesAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .SoftRestoreAgenceCoordonneesBancairesAsync(
                    request.CoordonneesBancairesId,
                    cancellationToken);

            if (comptesEquivalents.Any())
            {
                foreach (AgenceCoordonneesBancaires compte in comptesEquivalents)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesBancairesAsync(
                        request.CoordonneesBancairesId,
                        cancellationToken);
                }
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}