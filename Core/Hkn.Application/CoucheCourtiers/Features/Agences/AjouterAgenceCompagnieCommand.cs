using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Enums;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class AjouterAgenceCompagnieCommand : IRequest<AgenceCompagnie>
{
    public required Guid AgenceId { get; set; }
    public required Guid CompagnieId { get; set; }

    private class Handler : IRequestHandler<AjouterAgenceCompagnieCommand, AgenceCompagnie>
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

        public async Task<AgenceCompagnie> Handle(AjouterAgenceCompagnieCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceByIdAsync(
                     request.AgenceId,
                     false,
                     cancellationToken
                 );

            AgenceCompagnie? compagnie = await _courtiersServices
                 .GetCompagnieByIdAsync(
                     request.CompagnieId,
                     cancellationToken
                 );

            if (agence.Type == AgenceType.Agent)
                agence.CompagnieId = compagnie.Id;
            else
            {
                throw new Exception("Cette agence ne peut appartenir à une compagnie");
            }

            _ = await _courtiersServices
                .UpdateAgenceAsync(
                    agence,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return compagnie;
        }
    }
}
