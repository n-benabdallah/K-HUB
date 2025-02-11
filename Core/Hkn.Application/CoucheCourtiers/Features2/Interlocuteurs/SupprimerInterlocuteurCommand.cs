using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class SupprimerInterlocuteurCommand : IRequest<Interlocuteur>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerInterlocuteurCommand, Interlocuteur>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Interlocuteur> Handle(SupprimerInterlocuteurCommand request, CancellationToken cancellationToken)
        {
            Interlocuteur interlocuteur = await _courtiersServices
                .SoftDeleteInterlocuteurAsync(
                    request.Id,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return interlocuteur;
        }
    }
}