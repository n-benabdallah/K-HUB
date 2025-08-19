using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerEcheanceCommand : IRequest<Echeance>
{
    public required Guid DossierId { get; set; }
    public required EcheanceType Type { get; set; }
    public required EcheanceNature Nature { get; set; }
    public required float MontantTotal { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public required DateTimeOffset FinDate { get; set; }

    private class Handler : IRequestHandler<CreerEcheanceCommand, Echeance>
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

        public async Task<Echeance> Handle(CreerEcheanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Echeance dtoEcheance = _mapper.Map<Echeance>(request);
                dtoEcheance.Statut = EcheanceStatut.Attente;
                dtoEcheance.StatutDate = DateTimeOffset.Now;
                dtoEcheance.RestantDu = request.MontantTotal;

                Echeance echeance = await _comptaServices
                    .CreateEcheanceAsync(
                        dtoEcheance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return echeance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}