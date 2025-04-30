using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Module.Transactions.Interfaces;

public interface IXmlSepaGeneratorService
{
    void GenerateXml(LotPrelevements lotSource, CancellationToken cancellationToken = default);
}
 