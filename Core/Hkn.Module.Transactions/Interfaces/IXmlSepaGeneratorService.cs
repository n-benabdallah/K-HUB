using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface IXmlSepaGeneratorService
{
    Task GenerateXmlPrelevement(List<List<TransactionPrelevementSepa>> lotsTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default);
    Task GenerateXmlVirement(List<List<TransactionVirement>> lotTransactionsSource, CancellationToken cancellationToken = default);
}
 