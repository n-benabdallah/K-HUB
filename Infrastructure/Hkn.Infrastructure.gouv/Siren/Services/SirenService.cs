using AutoMapper;
using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Models;
using Hkn.Infrastructure.gouv.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Hkn.Infrastructure.Data.Siren.Services;
public class SirenService : ISirenService
{
    private const string _settings = "https://recherche-entreprises.api.gouv.fr/search";

    private readonly ILogger<SirenService> _logger;
    private readonly IMapper _mapper;
    public SirenService(
        ILogger<SirenService> logger,
        IMapper mapper)
    {
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<Etablissement?> GetEtablissementAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetEtablissementAsync)}");

        using HttpClient httpClient = new HttpClient();

        ApiHelper sirenApi = new(httpClient);

        try
        {
            HttpResponseMessage? response = await sirenApi.GetAsync(_settings +  "?q="+ siren);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            Root? results = JsonConvert.DeserializeObject<Root>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            Siege? siege = results?.Results?.First().Siege;

            if (siege == null)
                return null;

            // mapper etablissement <= siege

            return _mapper.Map<Etablissement>(siege);

        }
        catch
        {
            return null;
        }
    }
}
