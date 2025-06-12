using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlPrelevementsEnAttenteCommand : IRequest<bool>
{
    public required string ICS { get; set; }
    public required string HokenIban { get; set; }
    public DateTimeOffset DebutPrelevementDate { get; set; }
    public DateTimeOffset FinPrelevementDate { get; set; }
    public DateTimeOffset? NewPrelevementDate { get; set; }

    public class Handler : IRequestHandler<GenererXmlPrelevementsEnAttenteCommand, bool>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<bool> Handle(GenererXmlPrelevementsEnAttenteCommand request, CancellationToken cancellationToken)
        {
            await _transactionsServices.GenerateXmlPrelevementsFileAsync(request.ICS, request.HokenIban, request.DebutPrelevementDate, request.FinPrelevementDate, request.NewPrelevementDate, cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}