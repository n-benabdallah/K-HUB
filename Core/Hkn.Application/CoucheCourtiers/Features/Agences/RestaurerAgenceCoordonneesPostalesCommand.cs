using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RestaurerAgenceCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordonneesPostalesId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceCoordonneesPostalesCommand, AgenceCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(RestaurerAgenceCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales coordonneesPostales = await _courtiersServices
                .GetAgenceCoordonneesPostalesByIdAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken
                );

            Agence agence = await _courtiersServices
                .GetAgenceByIdAsync(
                    coordonneesPostales.AgenceId,
                    cancellationToken
                );

            // TODO : que faire si c'est bien supprimé en cascade mais restauration individuelle (agence ne va pas être restauré)
            // revoir le if
            if (agence.EstSupprime && agence.SuppressionToken != coordonneesPostales.SuppressionToken)
                throw new Exception("L'agence a été supprimée");

            AgenceCoordonneesPostalesFiltre filtreCompteEquivalent = new AgenceCoordonneesPostalesFiltre() {
                AgenceId = coordonneesPostales.AgenceId,
                InclureNonActif = false,
                Type = coordonneesPostales.Type,
                InclureSupprime = false
            };

            List<AgenceCoordonneesPostales>? comptesEquivalents = await _courtiersServices
                .FilterAgenceCoordonneesPostalesAsync(
                    filtreCompteEquivalent,
                    cancellationToken
                );

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                .SoftRestoreAgenceCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);

            if (comptesEquivalents.Any())
            {
                foreach (AgenceCoordonneesPostales compte in comptesEquivalents)
                {
                    _ = await _courtiersServices
                    .DeactivateAgenceCoordonneesPostalesAsync(
                        request.CoordonneesPostalesId,
                        cancellationToken);
                }
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}