using AutoMapper;
using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Helpers;
using Hkn.Infrastructure.Data.Siren.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

    private async Task<SirenRoot?> GetResultsAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentNullException(nameof(query), $"{nameof(SirenService)}.{nameof(GetResultsAsync)}");

        using HttpClient httpClient = new HttpClient();

        ApiHelper sirenApi = new(httpClient);

        try
        {
            HttpResponseMessage? response = await sirenApi.GetAsync(_settings + "?q=" + query);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            SirenRoot? results = JsonConvert.DeserializeObject<SirenRoot>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            results.Results = _mapper.Map<List<SirenResult>>(results.Results);

            SirenResult result = results.Results.First();

            if (result != null)
            {
                if (result.Finances != null)
                {
                    IList<JToken> list = result.Finances;
                    result.FinancesParAnnee = new List<SirenFinanceParAnnee>();

                    foreach (JToken annee in list)
                    {
                        result.FinancesParAnnee.Add(_mapper.Map<SirenFinanceParAnnee>(annee));
                    }
                }
            }

            return results;

        }
        catch
        {
            return null;
        }
    }

    public async Task<Siege?> GetSiegeAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? societe = results?.Results?.First(s => s.Siren == siren);

            if (societe == null)
                return null;

            SirenSiege? siege = societe.Siege;

            if (siege == null)
                return null;

            return _mapper.Map<Siege>(siege);

        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default)
    {
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if(result == null)
                return null;

            List<SirenDirigeant>? dirigeants = result.Dirigeants;

            if (dirigeants == null)
                return null;

            return _mapper.Map<List<Dirigeant>>(dirigeants);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool?> IsFermeeAsync(string siren, CancellationToken cancellationToken = default)
    {
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            DateTime? dateFermeture = result.DateFermeture;

            return dateFermeture != null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<CoordonneesPostales?> GetCoordonneesPostalesAsync(string siren, CancellationToken cancellationToken = default)
    {
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            CoordonneesPostales? coordonneesPostales = _mapper.Map<CoordonneesPostales>(result.Siege);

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
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            string? nom = result.NomRaisonSociale;

            if (nom == null)
            {
                nom = result.NomComplet;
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

            results = JsonConvert.DeserializeObject<SirenRoot>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            List<SirenEtablissement>? etablissements = result.MatchingEtablissements;

            return _mapper.Map<List<Etablissement>>(etablissements);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Societe?> GetSocieteAsync(string siren, CancellationToken cancellationToken = default)
    {
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            Societe societe = _mapper.Map<Societe>(results?.Results?.First(s => s.Siren == siren));

            if (societe == null)
                return null;

            return societe;
        }
        catch
        {
            return null;
        }
    }

    // TODO : renvoyer list finances
    public async Task<long?> GetDernierChiffreAffairesAsync(string siren, CancellationToken cancellationToken = default)
    {
        // TODO : tester si vide

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            Societe societe = _mapper.Map<Societe>(results?.Results?.First(s => s.Siren == siren));

            if (societe == null)
                return null;

            List<FinanceParAnnee>? finances = societe.Finances;

            if (finances == null)
                return null;

            int? derniereAnnee = finances.Max(e => e.Annee);

            long? dernierCA = finances.First(s => s.Annee == derniereAnnee).ChiffreAffaire;

            return dernierCA;
        }
        catch
        {
            return null;
        }
    }
    
    // TODO : renvoyer l'objet effectif
    public async Task<EffectifSalarie?> GetEffectifAsync(string siren, CancellationToken cancellationToken = default)
    {
        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            Societe societe = _mapper.Map<Societe>(results?.Results?.First(s => s.Siren == siren));

            if (societe == null)
                return null;

            return societe.EffectifSalarie;
        }
        catch
        {
            return null;
        }
    }
}
