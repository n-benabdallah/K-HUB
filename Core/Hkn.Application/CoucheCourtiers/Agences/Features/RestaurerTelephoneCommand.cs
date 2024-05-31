using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RestaurerTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }

    private class Handler : IRequestHandler<RestaurerTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(RestaurerTelephoneCommand request, CancellationToken cancellationToken)
        {
            AgenceTelephone dtoTelephone = await _courtiersServices
                 .GetTelephoneIdAsync(
                     request.TelephoneId,
                     cancellationToken
                 );

            AgenceTelephone telephone = await _courtiersServices
                .SoftRestoreTelephoneAsync(
                    dtoTelephone,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}