using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class CreerTransactionCBCommand : IRequest<TransactionCB>
{
    public required TransactionStatut Statut { get; set; }
    public required TransactionType Type { get; set; }
    public required TransactionMode Mode { get; set; }
    public required float Montant { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? DateTransaction { get; set; }
    public DateTimeOffset DateExpirationLien { get; set; }

    private class Handler : IRequestHandler<CreerTransactionCBCommand, TransactionCB>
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

        public async Task<TransactionCB> Handle(CreerTransactionCBCommand request, CancellationToken cancellationToken)
        {
            try
            {
                TransactionCB dtoTransactionCB = _mapper.Map<TransactionCB>(request);

                TransactionCB transactionCB = await _transactionsServices
                    .CreateTransactionCBAsync(
                        dtoTransactionCB,
                        cancellationToken);

                transactionCB.Id = transactionCB.ModuleId; // à changer quand il y aura LienTransaction

                //transactionCB = await _transactionsServices
                //     .UpdateTransactionAsync(
                //         transactionCB,
                //         cancellationToken
                //     );

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transactionCB;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
