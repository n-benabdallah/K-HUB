using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerAbonnementCommand : IRequest<Abonnement>
{
    public float MontantInitial { get; set; }
    public float MontantRecurrent { get; set; }
    public DateTimeOffset DebutDate { get; set; }
    public DateTimeOffset FinDate { get; set; }
    public AbonnementFrequence Frequence { get; set; }
    public int PrelevementJour { get; set; }

    private class Handler : IRequestHandler<CreerAbonnementCommand, Abonnement>
    {
        private readonly IAbonnementsService _abonnementsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(IAbonnementsService abonnementsService, IHokenDbContext context, IMapper mapper)
        {
            _abonnementsServices = abonnementsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Abonnement> Handle(CreerAbonnementCommand request, CancellationToken cancellationToken)
        {
            Abonnement dtoAbonnement = _mapper.Map<Abonnement>(request);

            Abonnement abonnement = await _abonnementsServices
                    .CreateAbonnementAsync(
                        dtoAbonnement,
                        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return abonnement;
        }
    }
}