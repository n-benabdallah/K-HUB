using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required AgenceCoordonneesBancaires CoordonneesBancaires { get; set; }

    private class Handler : IRequestHandler<ModifierCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(ModifierCoordonneesBancairesCommand request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires dtoCoordonneesBancaires = request.CoordonneesBancaires;

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .UpdateCoordonneesBancairesAsync(
                    dtoCoordonneesBancaires,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}