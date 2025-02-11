using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class CreerGroupementCommand : IRequest<Groupement>
{
    public required string Libelle { get; set; }

    private class Handler : IRequestHandler<CreerGroupementCommand, Groupement>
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

        public async Task<Groupement> Handle(CreerGroupementCommand request, CancellationToken cancellationToken)
        {
            Groupement dtoGroupement = _mapper.Map<Groupement>(request);

            Groupement groupement = await _courtiersServices
                 .CreateGroupementAsync(
                     dtoGroupement,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return groupement;
        }
    }
}
