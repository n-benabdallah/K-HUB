using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class SupprimerTelephoneCommand : IRequest<AgenceTelephone>
{
    public required Guid TelephoneId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerTelephoneCommand, AgenceTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<AgenceTelephone> Handle(SupprimerTelephoneCommand request, CancellationToken cancellationToken)
        {
            AgenceTelephone dtoTelephone = await _courtiersServices
                 .GetTelephoneIdAsync(
                     request.TelephoneId,
                     cancellationToken
                 );

            AgenceTelephone telephone = await _courtiersServices
                .SoftDeleteTelephoneAsync(
                    dtoTelephone,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}