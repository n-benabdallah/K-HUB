using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlVirementsEnAttenteCommand : IRequest<bool>
{
    public DateTimeOffset DebutVirementDate { get; set; }
    public DateTimeOffset FinVirementDate { get; set; }
    public DateTimeOffset? NewVirementDate { get; set; }

    public class Handler : IRequestHandler<GenererXmlVirementsEnAttenteCommand, bool>
    {
        private readonly ITransactionsService _transactionsServices;
        private readonly IHokenDbContext _context;

        public Handler(ITransactionsService transactionsService, IHokenDbContext context)
        {
            _transactionsServices = transactionsService;
            _context = context;
        }

        public async Task<bool> Handle(GenererXmlVirementsEnAttenteCommand request, CancellationToken cancellationToken)
        {
            await _transactionsServices.GenerateXmlVirementsFileAsync(request.DebutVirementDate, request.FinVirementDate, request.NewVirementDate, cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}