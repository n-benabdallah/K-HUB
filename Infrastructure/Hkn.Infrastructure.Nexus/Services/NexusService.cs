

using Hkn.Application.Common.Interfaces;
using Hkn.Core.Exceptions;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;

namespace Hkn.Infrastructure.Nexus.Services;

public class NexusService : IBlobStorageService
{
    private readonly HttpClient _httpClient;

    public NexusService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Stream> GetAsync(
        string id,
        string sha512,
        CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.GetStreamAsync($"/components/{id}");
        if (result is null) throw new NotFoundResourceException(id);
        var hasher = SHA512.Create();
        var hash = hasher.ComputeHash(result);
        if (Convert.ToBase64String(hash) == sha512)
            return result;

        throw new InvalidDataException();
    }

    public async Task<Stream> StoreAsync(
        Stream file,
        string repository,
        string directory,
        string name,
        CancellationToken cancellationToken = default)
    {
        using MultipartFormDataContent multipartContent = new()
        {
            { new StringContent("repository", Encoding.UTF8, MediaTypeNames.Text.Plain), repository },
            { new StringContent("raw.directory", Encoding.UTF8, MediaTypeNames.Text.Plain), directory },
            { new StringContent("raw.asset1.filename", Encoding.UTF8, MediaTypeNames.Text.Plain), name },
            { new StreamContent(file), "raw.asset1" }
        };

        var result = await _httpClient.PostAsync($"/components", multipartContent);
        result.EnsureSuccessStatusCode();

        return file;
    }
}
