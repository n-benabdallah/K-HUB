using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class AjouterGroupementsAgenceCommand : IRequest<Agence>
{
    public required List<Guid> GroupementsIds { get; set; }
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<AjouterGroupementsAgenceCommand, Agence>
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

        public async Task<Agence> Handle(AjouterGroupementsAgenceCommand request, CancellationToken cancellationToken)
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

                Groupement_Agence dtoGroupementAgence = new Groupement_Agence() { GroupementId = groupementId, AgenceId = request.AgenceId };

                _ = await _courtiersServices
                 .CreateGroupement_AgenceAsync(
                     dtoGroupementAgence,
                     cancellationToken
                 );
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return agence;
        }
    }
}