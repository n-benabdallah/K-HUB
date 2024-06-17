using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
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

            if (agence.EstSupprime && agence.SuppressionToken != coordonneesPostales.SuppressionToken)
            {
                throw new Exception("L'agence a été supprimée");
            }

            if (agence.CoordonneesPostales == null)
            {
                throw new Exception("Les coordonnées bancaires de l'agence n'ont pas été retrouvées");
            }

            AgenceCoordonneesPostales? compteEquivalent = agence.CoordonneesPostales.FirstOrDefault(e => e.EstActif && e.Type == coordonneesPostales.Type && e.EstSupprime == false);

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                .SoftRestoreAgenceCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);

            if (compteEquivalent != null)
            {
                _ = await _courtiersServices
                .DeactivateAgenceCoordonneesPostalesAsync(
                    request.CoordonneesPostalesId,
                    cancellationToken);
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}