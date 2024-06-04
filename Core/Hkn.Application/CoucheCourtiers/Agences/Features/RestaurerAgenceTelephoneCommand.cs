using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerAgenceTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RestaurerAgenceTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(RestaurerAgenceTelephoneCommand request, CancellationToken cancellationToken)
        {
            AgenceTelephone telephone = await _courtiersServices
                .SoftRestoreTelephoneAsync(
                    request.TelephoneId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}