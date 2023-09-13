using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Interfaces;

public interface IBlobStorageService
{
    Task<Stream> GetAsync(
        string path,
        string sha512,
        CancellationToken cancellationToken = default);

    Task<Stream> StoreAsync(
        Stream file,
        string repository,
        string directory,
        string name,
        CancellationToken cancellationToken = default);
}
