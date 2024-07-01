using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class CreerGroupement_AgenceCommand : IRequest<Groupement_Agence>
{
    public Guid GroupementId { get; set; }
    public Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<CreerGroupement_AgenceCommand, Groupement_Agence>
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

        public async Task<Groupement_Agence> Handle(CreerGroupement_AgenceCommand request, CancellationToken cancellationToken)
        {
            Groupement_Agence dtoGroupementAgence = _mapper.Map<Groupement_Agence>(request);

            Groupement_Agence groupementAgence = await _courtiersServices
                 .CreateGroupement_AgenceAsync(
                     dtoGroupementAgence,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupementAgence;
        }
    }
}
