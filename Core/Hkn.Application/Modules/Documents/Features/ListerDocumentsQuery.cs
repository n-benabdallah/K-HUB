using Hkn.Application.Modules.Documents.Interfaces;
using Hkn.Application.Modules.Documents.Models;
using MediatR;

namespace Hkn.Application.Modules.Documents.Features;

public class ListerDocumentsQuery : IRequest<IEnumerable<Document>>
{
    public class Handler : IRequestHandler<ListerDocumentsQuery, IEnumerable<Document>>
    {
        private readonly IDocumentsService _documentsService;

        public Handler(IDocumentsService documentsService)
        {
            _documentsService = documentsService;
        }

        public async Task<IEnumerable<Document>> Handle(
            ListerDocumentsQuery request,
            CancellationToken cancellationToken)
        {
            var documents = await _documentsService
                .GetDocumentsAsync(true, cancellationToken);

            return documents;
        }
    }
}
