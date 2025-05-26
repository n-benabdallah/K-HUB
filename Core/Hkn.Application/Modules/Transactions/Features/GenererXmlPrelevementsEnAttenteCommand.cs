using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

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

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<bool> Handle(GenererXmlPrelevementsEnAttenteCommand request, CancellationToken cancellationToken)
        {
            await _transactionsServices.GenerateXmlFileAsync(cancellationToken);

            return true;
        }
    }
}