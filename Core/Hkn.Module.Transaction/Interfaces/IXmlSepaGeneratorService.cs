using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface IXmlSepaGeneratorService
{
    Task GenerateXml(List<List<TransactionPrelevementSepa>> lotsTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default);
}
 