using Hkn.Application.Common.Enums.Pdf;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Documents.Interfaces;
using Hkn.Application.Modules.Documents.Models;
using MediatR;

namespace Hkn.Application.Modules.Documents.Features;

public class ObtenirDocumentPdfCommand : IRequest<Tuple<Document, Stream?>>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<ObtenirDocumentPdfCommand, Tuple<Document, Stream?>>
    {
        private readonly IDocumentsService _documentsService;
        private readonly IBlobStorageService _blobStorageService;
        private readonly IPdfService _pdfService;

        public Handler(
            IBlobStorageService blobStorageService,
            IDocumentsService documentsService,
            IPdfService pdfService)
        {
            _blobStorageService = blobStorageService;
            _documentsService = documentsService;
            _pdfService = pdfService;
        }

        public async Task<Tuple<Document, Stream?>> Handle(
            ObtenirDocumentPdfCommand request,
            CancellationToken cancellationToken)
        {
            Document? document = await _documentsService
                .GetDocumentAsync(request.Id, cancellationToken);

            if (document is null)
                throw new FileNotFoundException();

            var stream = await _blobStorageService
                .GetAsync(document.BlobStoragePath, document.Sha512, cancellationToken);

            if (stream is not null)
            {
                stream.Position = 0;
                stream = await _pdfService.WatermarkAsync(stream);
                stream.Position = 0;
                stream = await _pdfService.ElectronicallySignAsync(stream);
                stream.Position = 0;
                stream = await _pdfService.Secure(stream);
                stream.Position = 0;
                //stream = await _pdfService.CompressAsync(
                //    stream,
                //    CompressionLevel.Meilleure);
                //stream.Position = 0;
            }

            return new Tuple<Document, Stream?>(document, stream);
        }
    }
}
