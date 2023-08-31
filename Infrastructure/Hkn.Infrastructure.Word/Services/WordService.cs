using Ardalis.GuardClauses;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Hkn.Infrastructure.Word.Services;

public class WordService
{
    public async Task<Stream> PopulateValues()
    {
        return new MemoryStream();
    }
}
