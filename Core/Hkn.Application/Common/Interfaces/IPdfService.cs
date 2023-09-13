using Hkn.Application.Common.Enums.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
