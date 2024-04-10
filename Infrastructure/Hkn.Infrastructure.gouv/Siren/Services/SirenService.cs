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

    private async Task<Root?> GetResultAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetResultAsync)}");

        using HttpClient httpClient = new HttpClient();

        ApiHelper sirenApi = new(httpClient);

        try
        {
            HttpResponseMessage? response = await sirenApi.GetAsync(_settings + "?q=" + siren);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            Root? results = JsonConvert.DeserializeObject<Root>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            return results;

        }
        catch
        {
            return null;
        }
    }

    public async Task<Siege?> GetSiegeAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);

            Siege? siege = results?.Results?.First().Siege;

            if (siege == null)
                return null;

            return siege;

        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);

            List<Dirigeant>? dirigeants = results?.Results?.First().Dirigeants;

            if (dirigeants == null)
                return null;

            return dirigeants;

        }
        catch
        {
            return null;
        }
    }

    public async Task<bool?> GetFermeeAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);

            DateTime? dateFermeture = results?.Results?.First().DateFermeture;

            return dateFermeture != null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<CoordonneesPostales?> GetCoordonneesPostalesAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);

            CoordonneesPostales? coordonneesPostales = _mapper.Map<CoordonneesPostales>(results?.Results?.First().Siege);

            if (coordonneesPostales == null)
                return null;

            return coordonneesPostales;

        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Etablissement>?> GetEtablissementsAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);

            string? nom = results?.Results?.First().NomRaisonSociale;

            if (nom == null)
            {
                nom = results?.Results?.First().NomComplet;
                if (nom == null)
                {
                    return null;
                }
            }

            using HttpClient httpClient = new HttpClient();

            ApiHelper sirenApi = new(httpClient);

            HttpResponseMessage? response = await sirenApi.GetAsync(_settings + "?q=" + nom);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            results = JsonConvert.DeserializeObject<Root>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            List<Etablissement>? etablissements = results?.Results?.First().MatchingEtablissements;

            Etablissement? siege = results?.Results?.First().Siege;

            if (etablissements == null)
                return null;

            if (siege != null)
            {
                etablissements.Insert(0, siege);
            }

            return etablissements;
        }
        catch
        {
            return null;
        }
    }

    public async Task<Societe?> GetInfosSocieteAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            Root? results = await GetResultAsync(siren, cancellationToken);
             
            Societe? societe = _mapper.Map<Societe>(results?.Results?.First());

            if (societe == null)
                return null;

            return societe;

        }
        catch
        {
            return null;
        }
    }
}
