using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerQuittanceAssuranceCommand : IRequest<QuittanceAssurance>
{
    public required Guid ContratId { get; set; }
    public required Guid EcheanceId { get; set; }
    public required QuittanceStatut Statut { get; set; }
    public required DateTimeOffset StatutDate { get; set; }
    public required QuittanceNature Nature { get; set; }
    public required float ClientSommeTTC { get; set; }
    public required float CompagnieHT { get; set; }
    public required float CompagnieTTC { get; set; }
    public required float HokenCommission { get; set; }
    public required float CourtierHonoraires { get; set; }

    private class Handler : IRequestHandler<CreerQuittanceAssuranceCommand, QuittanceAssurance>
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

        public async Task<QuittanceAssurance> Handle(CreerQuittanceAssuranceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                QuittanceAssurance dtoQuittanceAssurance = _mapper.Map<QuittanceAssurance>(request);
                dtoQuittanceAssurance.Type = QuittanceType.Assurance;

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

                QuittanceAssurance quittanceAssurance = await _comptaServices
                    .CreateQuittanceAssuranceAsync(
                        dtoQuittanceAssurance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return quittanceAssurance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}