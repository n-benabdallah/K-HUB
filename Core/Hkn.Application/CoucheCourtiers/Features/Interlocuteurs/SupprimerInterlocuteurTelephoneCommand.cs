using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class SupprimerInterlocuteurTelephoneCommand : IRequest<InterlocuteurTelephone>
{
    public required Guid TelephoneId { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerInterlocuteurTelephoneCommand, InterlocuteurTelephone>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<InterlocuteurTelephone> Handle(SupprimerInterlocuteurTelephoneCommand request, CancellationToken cancellationToken)
        {
            InterlocuteurTelephone telephone = await _courtiersServices
                .SoftDeleteInterlocuteurTelephoneAsync(
                    request.TelephoneId,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return telephone;
        }
    }
}