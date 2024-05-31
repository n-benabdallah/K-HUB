using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerCoordonneesPostalesCommand : IRequest<AgenceCoordonneesPostales>
{
    public required Guid CoordoonneesPostalesId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerCoordonneesPostalesCommand, AgenceCoordonneesPostales>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesPostales> Handle(SupprimerCoordonneesPostalesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesPostales dtoCoordonnees = await _courtiersServices
                 .GetCoordonneesPostalesIdAsync(
                     request.CoordoonneesPostalesId,
                     cancellationToken
                 );

             //_ = await _courtiersServices
             //   .DeactivateCoordonneesPostalesAsync(
             //       dtoCoordonnees,
             //       cancellationToken);

            AgenceCoordonneesPostales coordonnees = await _courtiersServices
                .SoftDeleteCoordonneesPostalesAsync(
                    dtoCoordonnees,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}