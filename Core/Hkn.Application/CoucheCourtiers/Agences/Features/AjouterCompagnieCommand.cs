using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterCompagnieCommand : IRequest<AgenceCompagnie>
{
    public required Guid AgenceId { get; set; }
    public required string Libelle { get; set; }

    private class Handler : IRequestHandler<AjouterCompagnieCommand, AgenceCompagnie>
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

        public async Task<AgenceCompagnie> Handle(AjouterCompagnieCommand request, CancellationToken cancellationToken)
        {
            Agence agence = await _courtiersServices
                 .GetAgenceIdAsync(
                     request.AgenceId,
                     cancellationToken
                 );

            AgenceCompagnie? compagnie = await _courtiersServices
                 .GetCompagnieLibelleAsync(
                     request.Libelle,
                     cancellationToken
                 );

            if (compagnie == null)
            {
                AgenceCompagnie dtoCompagnie = _mapper.Map<AgenceCompagnie>(request);

                compagnie = await _courtiersServices
                     .AddCompagnieAsync(
                         dtoCompagnie,
                         request.AgenceId,
                         cancellationToken
                     );

                agence.CompagnieId = compagnie.Id;
            } 
            else
            {
                agence.CompagnieId = compagnie.Id;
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
