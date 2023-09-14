using Ardalis.GuardClauses;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Hkn.Infrastructure.Word.Models;

namespace Hkn.Infrastructure.Word.Services;

public class WordService
{
    public async Task<Stream> PopulateValues(
        string templatePath, 
        object viewModel)
    {
        MemoryStream stream = new MemoryStream();
        var writer
            = new HokenOpenXmlDocumentWriter(templatePath);

        writer.Identify(viewModel);
        writer.Write();
        writer.Save(stream);

        return stream;
    }
}
