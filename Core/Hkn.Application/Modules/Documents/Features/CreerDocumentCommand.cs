using Hkn.Application.Common;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Documents.Interfaces;
using Hkn.Application.Modules.Documents.Models;
using MediatR;
using Hkn.Utils;

namespace Hkn.Application.Modules.Documents.Features;

public class CreerDocumentCommand : IRequest<Document>
{
    public required string Name { get; set; }

    public required string ContentType { get; set; }

    public required Stream Document { get; set; }

    public class Handler : IRequestHandler<CreerDocumentCommand, Document>
    {
        private readonly IHokenDbContext _context;
        private readonly IBlobStorageService _blobStorageService;
        private readonly IDocumentsService _documentsService;

        public Handler(
            IBlobStorageService blobStorageService, 
            IDocumentsService documentsService,
            IHokenDbContext context)
        {
            _blobStorageService = blobStorageService;
            _documentsService = documentsService;
            _context = context;
        }

        public async Task<Document> Handle(CreerDocumentCommand request, CancellationToken cancellationToken)
        {
            request.Document.Position = 0;
            var result = await _blobStorageService.StoreAsync(
                request.Document,
                "documents-test",
                "/tests",
                request.Name, 
                cancellationToken);

            string blobPath = Path.Combine("/repository", "documents-test", "tests", request.Name)
                .Replace(Path.DirectorySeparatorChar, '/');

            var document = await _documentsService.CreateDocumentAsync(new Models.Document
            {
                Name = request.Name,
                MimeType = request.ContentType,
                BlobStoragePath = blobPath,
                Sha512 = string.Empty,
                Related = Guid.Empty
            }, cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);
            return document;
        }
    }
}
