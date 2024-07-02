using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class RetirerGroupementsAgenceCommand : IRequest<Agence>
{
    public required List<Guid> GroupementsIds { get; set; }
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<RetirerGroupementsAgenceCommand, Agence>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Agence> Handle(RetirerGroupementsAgenceCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            foreach (Guid groupementId in request.GroupementsIds)
            {
                _ = await _courtiersServices
                 .GetGroupementByIdAsync(
                     groupementId,
                     cancellationToken
                 );

                _ = await _courtiersServices
                .DeleteGroupement_AgenceAsync(
                    groupementId,
                    request.AgenceId,
                    cancellationToken
                 );
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}