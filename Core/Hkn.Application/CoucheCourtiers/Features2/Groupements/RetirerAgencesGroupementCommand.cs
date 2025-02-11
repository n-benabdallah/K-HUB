using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class RetirerAgencesGroupementCommand : IRequest<Groupement>
{
    public required Guid GroupementId { get; set; }
    public required List<Guid> AgencesIds { get; set; }

    private class Handler : IRequestHandler<RetirerAgencesGroupementCommand, Groupement>
    {
        private readonly IHokenDbContext _context;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, ICourtierService courtierService)
        {
            _context = context;
            _courtiersServices = courtierService;
        }

        public async Task<Groupement> Handle(RetirerAgencesGroupementCommand request, CancellationToken cancellationToken)
        {
            Groupement groupement = await _courtiersServices
                 .GetGroupementByIdAsync(
                     request.GroupementId,
                     cancellationToken
                 );

            foreach (Guid agenceId in request.AgencesIds)
            {
                _ = await _courtiersServices
                 .GetAgenceByIdAsync(
                     agenceId,
                     cancellationToken
                 );

                _ = await _courtiersServices
                .DeleteGroupement_AgenceAsync(
                    request.GroupementId,
                    agenceId,
                    cancellationToken
                 );
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupement;
        }
    }
}