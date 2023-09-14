using Hkn.Application.Common.Enums.Pdf;

namespace Hkn.Application.Common.Interfaces;

public interface IPdfService
{
    Task<List<MemoryStream>> SplitAsync(
        Stream stream,
        List<int> separations);

    Task<MemoryStream> MergeAsync(
        IEnumerable<Stream> streams);

    Task<MemoryStream> WatermarkAsync(
        Stream stream);

    Task<MemoryStream> CompressAsync(
        Stream stream,
        CompressionLevel pdfCompressionLevel);

    Task<MemoryStream> ElectronicallySignAsync(
        Stream stream);

    Task<Stream> Secure(Stream stream);
}
