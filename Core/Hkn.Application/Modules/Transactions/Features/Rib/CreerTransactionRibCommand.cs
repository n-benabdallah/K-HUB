using AutoMapper;
using Hkn.Application.Common.Enums;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class CreerTransactionRibCommand : IRequest<TransactionRib>
{
    public required CoordonneesBancairesType Type { get; set; }
    public required string Titulaire { get; set; }
    public required string Domiciliation { get; set; }
    public required string Iban { get; set; }
    public required string Bic { get; set; }

    private class Handler : IRequestHandler<CreerTransactionRibCommand, TransactionRib>
    {
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;
        private readonly ITransactionsRibService _transactionsRibServices;

        public Handler(IHokenDbContext context, IMapper mapper, ITransactionsRibService transactionRibService)
        {
            _context = context;
            _mapper = mapper;
            _transactionsRibServices = transactionRibService;
        }

        public async Task<TransactionRib> Handle(CreerTransactionRibCommand request, CancellationToken cancellationToken)
        {
            TransactionRib dtoTransactionRib = _mapper.Map<TransactionRib>(request);

            TransactionRib transactionRib = await _transactionsRibServices
                .CreateTransactionRibAsync(
                    dtoTransactionRib,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return transactionRib;
        }
    }
}