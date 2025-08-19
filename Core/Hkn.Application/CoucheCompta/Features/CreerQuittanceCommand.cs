using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerQuittanceCommand : IRequest<Quittance>
{
    public required Guid ContratId { get; set; }
    public required Guid EcheanceId { get; set; }
    public required QuittanceStatut Statut { get; set; }
    public required DateTimeOffset StatutDate { get; set; }
    public required QuittanceType Type { get; set; }
    public required QuittanceNature Nature { get; set; }
    public required float ClientSommeTTC { get; set; }

    private class Handler : IRequestHandler<CreerQuittanceCommand, Quittance>
    {
        private readonly IComptaService _comptaServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IComptaService comptaService, IHokenDbContext context, IMapper mapper)
        {
            _comptaServices = comptaService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Quittance> Handle(CreerQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance dtoQuittance = _mapper.Map<Quittance>(request);

                Quittance quittance = await _comptaServices
                    .CreateQuittanceAsync(
                        dtoQuittance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}