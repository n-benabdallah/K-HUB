using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class CreerMandatCommand : IRequest<Mandat>
{
    public required string RumId { get; set; }
    public required string ICS { get; set; }
    public required Guid DossierId { get; set; }
    public required Guid HokenRibId { get; set; }
    public required Guid ClientRibId { get; set; }
    public DateTimeOffset? DernierPrelevementDate { get; set; }
    public required bool EstActif { get; set; }
    public required DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset? FinDate { get; set; }

    private class Handler : IRequestHandler<CreerMandatCommand, Mandat>
    {
        private readonly IMandatsService _mandatsServices;
        private readonly ITransactionsRibService _transactionsRibServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IMandatsService mandatsService, ITransactionsRibService transactionsRibService, IHokenDbContext context, IMapper mapper)
        {
            _mandatsServices = mandatsService;
            _transactionsRibServices = transactionsRibService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Mandat> Handle(CreerMandatCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Mandat dtoMandat = _mapper.Map<Mandat>(request);

                // TODO : vérifier l'existence du dossierId

                _ = await _transactionsRibServices.GetTransactionRibByIdAsync(dtoMandat.HokenRibId, cancellationToken);

                _ = await _transactionsRibServices.GetTransactionRibByIdAsync(dtoMandat.ClientRibId, cancellationToken);

                MandatFiltre filtre = new MandatFiltre() { ClientRibId = dtoMandat.ClientRibId, HokenRibId = dtoMandat.HokenRibId, InclureNonActif = false };
                List<Mandat> liste = await _mandatsServices
                    .FilterMandatsAsync(
                        filtre,  
                        cancellationToken);

                liste = liste.Where(mand => mand.FinDate == null || mand.FinDate > dtoMandat.DebutDate).ToList();

                if (liste.Count > 0)
                {
                    throw new ArgumentException(
                        "Il existe déjà un mandat actif pour ces deux parties sur ces dates.");
                }

                Mandat mandat = await _mandatsServices
                    .CreateMandatAsync(
                        dtoMandat,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return mandat;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}