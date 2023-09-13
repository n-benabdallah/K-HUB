using Hkn.Application.Modules.Documents.Models;

namespace Hkn.Application.Modules.Documents.Interfaces;

public interface IDocumentsService
{
    Task<Document> CreateDocumentAsync(
        Document document,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Document>> GetDocumentsAsync(
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default);

    Task<Document> GetDocumentAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
