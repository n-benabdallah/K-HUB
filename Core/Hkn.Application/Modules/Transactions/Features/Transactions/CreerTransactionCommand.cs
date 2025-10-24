using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionCommand : IRequest<Transaction>
{
    public required TransactionStatut Statut { get; set; } 
    public required TransactionType Type { get; set; }
    public required TransactionMode Mode { get; set; }
    public required float Montant { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public required string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }

    private class Handler : IRequestHandler<CreerTransactionCommand, Transaction>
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

        public async Task<Transaction> Handle(CreerTransactionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Transaction dtoTransaction = _mapper.Map<Transaction>(request);

                Transaction transaction = await _transactionsServices
                    .CreateTransactionAsync(
                        dtoTransaction,
                        cancellationToken);

                transaction.Id = transaction.ModuleId; // à changer quand il y aura LienTransaction

                transaction = await _transactionsServices
                     .UpdateTransactionAsync(
                         transaction,
                         cancellationToken
                     );

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transaction;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}