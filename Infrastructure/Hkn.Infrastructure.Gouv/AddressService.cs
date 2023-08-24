using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Application.Infrastructures.Gouv.Enums;
using Hkn.Infrastructure.Gouv.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Hkn.Infrastructure.Gouv;

public class AddressService : IAdresseService
{
    private readonly ILogger<AddressService> _logger;
    private readonly IMapper _mapper;
    private readonly HttpClient _httpClient;

    public AddressService(
        ILogger<AddressService> logger,
        IMapper mapper,
        HttpClient httpClient)
    {
        _logger = logger;
        _mapper = mapper;
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Adresse>> GetAddresses(
        string query,
        int limit = 15,
        bool autocomplete = true,
        TypeEnum? type = null,
        int? postcode = null,
        int? citycode = null,
        CancellationToken cancellationToken = default
        )
    {
        if (string.IsNullOrWhiteSpace(query)) throw new ArgumentNullException(nameof(query));
        if (query.Length < 3 || query.Length > 200) throw new ArgumentNullException(nameof(query));

        var paramsDictionary = new Dictionary<string, string>
        {
            { "q", query.Trim() },
            { "limit", limit.ToString() },
            { "autocomplete", autocomplete ? "1" : "0" },
        };

        if (type.HasValue) paramsDictionary.Add("type", Enum.GetName(type.Value)!.ToLowerInvariant());
        if (postcode.HasValue) paramsDictionary.Add("postcode", postcode.Value.ToString());
        if (citycode.HasValue) paramsDictionary.Add("citycode", citycode.Value.ToString());

        string paramsString = await new FormUrlEncodedContent(paramsDictionary).ReadAsStringAsync(cancellationToken);

        var result = await _httpClient.GetFromJsonAsync<FeatureCollection>($"/search?{paramsString}", cancellationToken);
        ArgumentNullException.ThrowIfNull(result);

        // TODO: Déterminer si on veut retourner de la suggestion moins précise à l'utilisateur
        // comme un lieu dit ou une rue si aucun numéro n'existe dessus (en tout cas pas trouvé
        // dans la recherche)
        result.Features = result.Features.Where(x => x.Properties.Type == "housenumber");

        return _mapper.Map<List<Adresse>>(result.Features);
    }

    public async Task<IEnumerable<Adresse>> GetAddresses(
        double longitude,
        double latitude,
        int limit = 15,
        TypeEnum? type = null,
        CancellationToken cancellationToken = default
        )
    {
        var paramsDictionary = new Dictionary<string, string>
        {
            { "lon", longitude.ToString() },
            { "lat", latitude.ToString() },
            { "limit", limit.ToString() },
        };

        if (type.HasValue) paramsDictionary.Add("type", Enum.GetName(type.Value)!.ToLowerInvariant());

        string paramsString = await new FormUrlEncodedContent(paramsDictionary).ReadAsStringAsync(cancellationToken);

        var result = await _httpClient.GetFromJsonAsync<FeatureCollection>($"/reverse?{paramsString}", cancellationToken);
        ArgumentNullException.ThrowIfNull(result);

        return _mapper.Map<List<Adresse>>(result.Features);
    }
}
