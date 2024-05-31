using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerMomentCleCommand : IRequest<AgenceMomentCle>
{
    public required Guid MomentCleId { get; set; }

    private class Handler : IRequestHandler<SupprimerMomentCleCommand, AgenceMomentCle>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceMomentCle> Handle(SupprimerMomentCleCommand request, CancellationToken cancellationToken)
        {
            AgenceMomentCle dtoMomentCle = await _courtiersServices
                 .GetMomentCleIdAsync(
                     request.MomentCleId,
                     cancellationToken
                 );

            AgenceMomentCle moment = await _courtiersServices
                .SoftDeleteMomentCleAsync(
                    dtoMomentCle,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return moment;
        }
    }
}
