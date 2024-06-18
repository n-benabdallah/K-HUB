/*
namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class CreerCompagnieCommand : IRequest<AgenceCompagnie>
{
    public required string Libelle { get; set; }

    private class Handler : IRequestHandler<CreerCompagnieCommand, AgenceCompagnie>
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

        public async Task<AgenceCompagnie> Handle(CreerCompagnieCommand request, CancellationToken cancellationToken)
        {
            AgenceCompagnie dtoCompagnie = _mapper.Map<AgenceCompagnie>(request);

            AgenceCompagnie compagnie = await _courtiersServices
                 .CreateCompagnieAsync(
                     dtoCompagnie,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return compagnie;
        }
    }
}
*/