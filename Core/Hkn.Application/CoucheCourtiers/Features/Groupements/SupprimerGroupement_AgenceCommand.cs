using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class SupprimerGroupement_AgenceCommand : IRequest<Groupement_Agence>
{
    public required Guid GroupementId { get; set; }
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<SupprimerGroupement_AgenceCommand, Groupement_Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Groupement_Agence> Handle(SupprimerGroupement_AgenceCommand request, CancellationToken cancellationToken)
        {
            Groupement_Agence groupement_agence = await _courtiersServices
                .DeleteGroupement_AgenceAsync(
                    request.GroupementId,
                    request.AgenceId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupement_agence;
        }
    }
}
