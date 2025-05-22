using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface IXmlSepaGeneratorService
{
    Task GenerateXml(List<TransactionPrelevementSepa> lotTransactionsSource, bool firstPrel, CancellationToken cancellationToken = default);
}
 