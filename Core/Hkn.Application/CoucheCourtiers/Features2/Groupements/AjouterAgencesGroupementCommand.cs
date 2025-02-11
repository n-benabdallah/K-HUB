using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class AjouterAgencesGroupementCommand : IRequest<Groupement>
{
    public required Guid GroupementId { get; set; }
    public required List<Guid> AgencesIds { get; set; }

    private class Handler : IRequestHandler<AjouterAgencesGroupementCommand, Groupement>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICourtierService _courtiersServices;

        public Handler(IHokenDbContext context, IMapper mapper, ICourtierService courtierService)
        {
            _context = context;
            _mapper = mapper;
            _courtiersServices = courtierService;
        }

        public async Task<Groupement> Handle(AjouterAgencesGroupementCommand request, CancellationToken cancellationToken)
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

                Groupement_Agence dtoGroupementAgence = new Groupement_Agence() { GroupementId = request.GroupementId, AgenceId = agenceId };

                _ = await _courtiersServices
                 .CreateGroupement_AgenceAsync(
                     dtoGroupementAgence,
                     cancellationToken
                 );
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupement;
        }
    }
}
