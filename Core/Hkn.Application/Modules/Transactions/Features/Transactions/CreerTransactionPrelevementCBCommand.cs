using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionPrelevementCBCommand : IRequest<TransactionPrelevementCB>
{
    public required TransactionStatut Statut { get; set; }
    public required float Montant { get; set; }
    public required TransactionDevise Devise { get; set; } = TransactionDevise.Euro;
    public required string Libelle { get; set; }
    public Guid HokenRibId { get; set; }
    public DateTimeOffset? TransactionDate { get; set; }
    public DateTimeOffset? PrelevementDate { get; set; }
    public required string ClientEmail { get; set; }
    public Guid AbonnementId { get; set; }
    public Guid DossierId { get; set; }

    private class Handler : IRequestHandler<CreerTransactionPrelevementCBCommand, TransactionPrelevementCB>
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

        public async Task<TransactionPrelevementCB> Handle(CreerTransactionPrelevementCBCommand request, CancellationToken cancellationToken)
        {
            try
            {
                TransactionPrelevementCB dtoTransactionPrelevementCB = _mapper.Map<TransactionPrelevementCB>(request);

                dtoTransactionPrelevementCB.Id = Guid.NewGuid(); // MOCK  à changer quand il y aura LienTransaction
                dtoTransactionPrelevementCB.Mode = TransactionMode.PrelevementCB;
                dtoTransactionPrelevementCB.Type = TransactionType.Credit;

                TransactionPrelevementCB transactionPrelevementCB = await _transactionsServices
                    .CreateTransactionPrelevementCBAsync(
                        dtoTransactionPrelevementCB,
                        request.ClientEmail,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return transactionPrelevementCB;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}