using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionVirementCommand : IRequest<TransactionVirement>
{
    public required TransactionStatut Statut { get; set; }
    public required TransactionType Type { get; set; }
    public required float Montant { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public required string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    public Guid ClientRibId { get; set; }
    public DateTimeOffset? TransfertDate { get; set; }
    public DateTimeOffset? VirementDate { get; set; }
    public Guid DossierId { get; set; }

    private class Handler : IRequestHandler<CreerTransactionVirementCommand, TransactionVirement>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper)
        {
            _transactionsServices = transactionsService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<TransactionVirement> Handle(CreerTransactionVirementCommand request, CancellationToken cancellationToken)
        {
            try
            {
                TransactionVirement dtoTransactionVirement = _mapper.Map<TransactionVirement>(request);

                dtoTransactionVirement.Id = Guid.NewGuid(); // MOCK  à changer quand il y aura LienTransaction
                dtoTransactionVirement.Mode = TransactionMode.Virement;

                TransactionVirement transactionVirement = await _transactionsServices
                    .CreateTransactionVirementAsync(
                        dtoTransactionVirement,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transactionVirement;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}