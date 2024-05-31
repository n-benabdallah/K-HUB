using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordonneesBancairesId { get; set; }

    private class Handler : IRequestHandler<RestaurerCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(RestaurerCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires dtoCoordonneesBancaires = await _courtiersServices
                 .GetCoordonneesBancairesIdAsync(
                     request.CoordonneesBancairesId,
                     cancellationToken
                 );

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .SoftRestoreCoordonneesBancairesAsync(
                    dtoCoordonneesBancaires,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}