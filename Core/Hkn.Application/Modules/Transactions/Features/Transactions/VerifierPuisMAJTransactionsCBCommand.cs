using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class VerifierPuisMAJTransactionsCBCommand : IRequest<List<Transaction>>
{
    public class Handler : IRequestHandler<VerifierPuisMAJTransactionsCBCommand, List<Transaction>>
    {
        private readonly IMediator _mediator;

        public Handler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<Transaction>> Handle(VerifierPuisMAJTransactionsCBCommand request, CancellationToken cancellationToken)
        {
            try
            {
                VerifierLiensCBActifsQuery verifierLiensCBQuery = new();
                List<Transaction> listeAVerifier = await _mediator.Send(verifierLiensCBQuery, cancellationToken);
                List<Guid> ids = listeAVerifier.Select(e => e.ModuleId).ToList();

                MettreAJourTransactionsCommand majCommand = new() { Ids = ids };
                _ = await _mediator.Send(majCommand, cancellationToken);

                return await _mediator.Send(verifierLiensCBQuery, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}