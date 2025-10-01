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
        private readonly IMediator _mediator;

        public Handler(IComptaService comptaService, IHokenDbContext context, IMapper mapper, IMediator mediator)
        {
            _comptaServices = comptaService;
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<Quittance> Handle(CreerQuittanceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Quittance dtoQuittance = _mapper.Map<Quittance>(request);

                QuittanceFiltre qFiltre = new() { EcheanceId = request.EcheanceId, InclureSupprime = false };
                FiltrerQuittancesQuery filterCommand = new() { Filtre = qFiltre };
                List<Quittance> quittanceListe = await _mediator.Send(filterCommand, cancellationToken);

                float sommeQuittances = quittanceListe.Select(e => e.ClientSommeTTC).Sum();

                RecupererEcheanceParIdQuery echeanceCommand = new() { Id = request.EcheanceId };
                Echeance echeance = await _mediator.Send(echeanceCommand, cancellationToken);

                if (sommeQuittances + request.ClientSommeTTC > echeance.MontantTotal)
                {
                    throw new Exception("La somme des quittances ne peut pas être supérieure à celle de l'échéance associée.");
                }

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