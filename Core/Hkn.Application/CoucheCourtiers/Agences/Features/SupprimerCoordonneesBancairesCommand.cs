using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordoonneesBancairesId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(SupprimerCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires dtoCoordonnees = await _courtiersServices
                 .GetCoordonneesBancairesIdAsync(
                     request.CoordoonneesBancairesId,
                     cancellationToken
                 );

             //_ = await _courtiersServices
             //   .DeactivateCoordonneesBancairesAsync(
             //       dtoCoordonnees,
             //       cancellationToken);

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .SoftDeleteCoordonneesBancairesAsync(
                    dtoCoordonnees,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}