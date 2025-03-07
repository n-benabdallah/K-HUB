using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class RecupererTransactionParIdQuery : IRequest<Transaction>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererTransactionParIdQuery, Transaction>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context, IMapper mapper)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<Transaction> Handle(RecupererTransactionParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {

                Transaction transaction  = await _transactionsServices.GetTransactionByIdAsync(request.Id, cancellationToken);

                return transaction;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
