using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class MettreAJourTransactionsCommand : IRequest<bool>
{
    public required List<Guid> Ids { get; set; }

    private class Handler : IRequestHandler<MettreAJourTransactionsCommand, bool>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<bool> Handle(MettreAJourTransactionsCommand request, CancellationToken cancellationToken)
        {
            await _transactionsServices
                .UpdateTransactionsStatusAsync(
                    request.Ids,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
