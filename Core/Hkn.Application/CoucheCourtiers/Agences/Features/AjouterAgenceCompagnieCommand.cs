using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceCompagnieCommand : IRequest<AgenceCompagnie>
{
    public required Guid AgenceId { get; set; }
    // TODO : changer en CompagnieId
    public required string Libelle { get; set; }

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
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            // TODO : changer en GetCompagnieById
            AgenceCompagnie? compagnie = await _courtiersServices
                 .GetCompagnieLibelleAsync(
                     request.Libelle,
                     cancellationToken
                 );

            // TODO : CompagnieId si type = agent
            agence.CompagnieId = compagnie.Id;

            _ = await _courtiersServices
                .UpdateAgenceAsync(
                    agence,
                    cancellationToken);
           
            _ = await _context.SaveChangesAsync(cancellationToken);

            return compagnie;
        }
    }
}
