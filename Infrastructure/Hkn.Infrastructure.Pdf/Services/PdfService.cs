using Hkn.Application.Common.Enums.Pdf;
using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Pdf.Options;
using Microsoft.Extensions.Options;
using SelectPdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Pdf.Services;

// A verifier mais le nuget community edition est gratuit
// Meme sinon le prix est plutot raisonnable, genre 500 dollars
// https://selectpdf.com/community-edition/

public class PdfService : IPdfService
{
    private readonly IOptions<PdfOptions> _options;

    public PdfService(IOptions<PdfOptions> options)
    {
        _options = options;
    }

    public async Task<List<MemoryStream>> SplitAsync(
        Stream stream,
        List<int> separations)
    {
        PdfDocument pdfDocument = new PdfDocument(stream);
        List<MemoryStream> streams = new List<MemoryStream>();
        List<PdfDocument> pdfDocuments = new List<PdfDocument>();
        int currentStartPage = 1;

        foreach(int separation in separations.OrderBy(x => x))
        {
            PdfDocument splitedDocument = new PdfDocument();
            int lastPage = 0;

            if (separations.Last() == separation)
                lastPage = pdfDocument.Pages.Count;
            else
                lastPage = separations.IndexOf(separation) + 1;

            for (int i = currentStartPage; i <= lastPage; i++)
            {
                splitedDocument.AddPage(pdfDocument.Pages[0]);
            }

            pdfDocuments.Add(new PdfDocument());
        }

        foreach (PdfDocument splitedDocument in pdfDocuments)
        {
            MemoryStream memoryStream = new MemoryStream();
            splitedDocument.Save(memoryStream);
            streams.Add(memoryStream);
        }

        return streams;
    }

    public async Task<MemoryStream> MergeAsync(
        IEnumerable<Stream> streams)
    {
        PdfDocument pdfDocument = new PdfDocument();

        foreach (Stream stream in streams)
        {
            pdfDocument.Append(new PdfDocument(stream));
        }

        MemoryStream memoryStream = new MemoryStream();
        pdfDocument.Save(memoryStream);

        return memoryStream;
    }

    public async Task<MemoryStream> WatermarkAsync(
        Stream stream)
    {
        stream.Position = 0;
        PdfDocument document = new PdfDocument(stream);
        PdfTemplate template = document.AddTemplate(document.Pages[0].ClientRectangle);
        template.Background = true;

        foreach (PdfPage page in document.Pages)
        {
            for (int i = 0; i < page.ClientRectangle.Width * 2; i += 50)
            {
                for (int j = -(int)page.ClientRectangle.Height; j < page.ClientRectangle.Height; j += 50)
                {
                    PdfImageElement img = new PdfImageElement(i, j, 30,
                        $"../../Infrastructure/Hkn.Infrastructure.Pdf/Images/hoken.png");
                    img.Transparency = 50;
                    img.Rotate(45);
                    template.Add(img);
                }
            }
        }

        MemoryStream memoryStream = new MemoryStream();
        document.Save(memoryStream);

        return memoryStream;
    }

    public async Task<MemoryStream> CompressAsync(
        Stream stream, 
        CompressionLevel pdfCompressionLevel)
    {
        PdfDocument pdfDocument = new PdfDocument();
        pdfDocument.CompressionLevel = (PdfCompressionLevel)pdfCompressionLevel;

        MemoryStream memoryStream = new MemoryStream();
        pdfDocument.Save(memoryStream);
        return memoryStream;
    }

    // https://datatracker.ietf.org/doc/html/rfc7995#section-3.3
    // https://helpx.adobe.com/fr/acrobat/kb/certificate-signatures.html
    // Il faut vérifier la validitier de la démarche, ce sur quoi il faut apposer la signature.
    public async Task<MemoryStream> ElectronicallySignAsync(
        Stream stream)
    {
        PdfDocument pdfDocument = new PdfDocument(stream);

        PdfDigitalCertificatesCollection certificates =
            PdfDigitalCertificatesStore.GetCertificates(
                _options.Value.Certificate.Path,
                _options.Value.Certificate.Password);
        PdfDigitalCertificate certificate = certificates[0];

        PdfDigitalSignatureElement signature =
    new PdfDigitalSignatureElement(
            pdfDocument.Pages[pdfDocument.Pages.Count - 1].ClientRectangle,
            certificate);
        signature.Reason = "Security";
        signature.ContactInfo = _options.Value.Signature.ContactInfo;
        signature.Location = "Lyon";

        pdfDocument.Pages[pdfDocument.Pages.Count - 1].Add(signature);

        MemoryStream memoryStream = new MemoryStream();
        pdfDocument.Save(memoryStream);
        return memoryStream;
    }

    public async Task<Stream> Secure(Stream stream)
    {
        //PdfSecurityManager security = new PdfSecurityManager();
        //security.Load(stream);

        //security.EncryptionAlgorithm = PdfEncryptionAlgorithm.AES;
        //security.EncryptionKeySize = PdfEncryptionKeySize.EncryptKey256Bit;

        //// set document passwords
        //security.OwnerPassword = "test1";
        //security.UserPassword = "test2";

        //set document permissions
        //security.CanAssembleDocument = false;
        //security.CanCopyContent = false;
        //security.CanEditAnnotations = false;
        //security.CanEditContent = false;
        //security.CanFillFields = false;
        //security.CanPrint = true;

        // add the digital signature
        //security.Sign(
        //    _options.Value.Certificate.Path,
        //    _options.Value.Certificate.Password
        //    );

        // save pdf document
        //stream.Position = 0;
        //security.Save(stream);

        //// close pdf document
        //security.Close();

        return stream;
    }
}
