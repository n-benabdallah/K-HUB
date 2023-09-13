

using Hkn.Application.Common.Interfaces;
using Hkn.Core.Exceptions;
using System.Net.Mime;
using System.Text;
using Hkn.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.Web;

namespace Hkn.Infrastructure.Nexus.Services;

public class NexusService : IBlobStorageService
{
    private readonly HttpClient _httpClient;

    public NexusService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Stream> GetAsync(
        string path,
        string sha512,
        CancellationToken cancellationToken = default)
    {
        List<string> segments = new List<string>();

        foreach(string segment in path.Split('/'))
        {
            segments.Add(Uri.EscapeDataString(segment));
        }

        path = string.Join('/', segments);

        var result = await _httpClient.GetStreamAsync($"{path}");
        if (result is null) throw new NotFoundResourceException(path);
        MemoryStream memoryStream = new MemoryStream();
        await result.CopyToAsync(memoryStream, cancellationToken);
        return memoryStream;
        // TODO
        // On devrait vérifier la conformité des données avec ce qu'il y a en base de données
        // Mais cela ne marche pas pour l'instant avec le SHA512
    }

    public async Task<Stream> StoreAsync(
        Stream file,
        string repository,
        string directory,
        string name,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "file");
        request.RequestUri = new Uri($"{_httpClient.BaseAddress}service/rest/v1/components?repository={repository}");
        using var content = new MultipartFormDataContent
        {
            { new StreamContent(file), "raw.asset1", name },

            { new StringContent(directory), "raw.directory" },
            { new StringContent(name), "raw.asset1.filename" }
        };

        request.Content = content;

        var response = await _httpClient.SendAsync(request);
        if (response.IsSuccessStatusCode)
            return file;

        throw new InvalidDataException();
    }
}
