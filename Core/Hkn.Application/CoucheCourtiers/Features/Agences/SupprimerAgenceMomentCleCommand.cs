using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class SupprimerAgenceMomentCleCommand : IRequest<AgenceMomentCle>
{
    public required Guid MomentCleId { get; set; }

    private class Handler : IRequestHandler<SupprimerAgenceMomentCleCommand, AgenceMomentCle>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceMomentCle> Handle(SupprimerAgenceMomentCleCommand request, CancellationToken cancellationToken)
        {
            AgenceMomentCle moment = await _courtiersServices
                .SoftDeleteAgenceMomentCleAsync(
                    request.MomentCleId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return moment;
        }
    }
}
