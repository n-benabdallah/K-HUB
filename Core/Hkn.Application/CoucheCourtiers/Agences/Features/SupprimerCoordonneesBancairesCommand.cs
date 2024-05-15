using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Enums;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerCoordonneesBancairesCommand : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordoonneesBancairesId { get; set; }

    private class Handler : IRequestHandler<SupprimerCoordonneesBancairesCommand, AgenceCoordonneesBancaires>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, IMapper mapper, ICourtierService courtierService)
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

            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                .DeleteCoordonneesBancairesAsync(
                    dtoCoordonnees,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return coordonnees;
        }
    }
}