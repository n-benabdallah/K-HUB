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
    private readonly IApiHelper _apiHelper;

    public SirenService(
        ILogger<SirenService> logger,
        IMapper mapper,
        IApiHelper apiHelper)
    {
        _logger = logger;
        _mapper = mapper;
        _apiHelper = apiHelper;
    }

    private async Task<SirenRoot?> GetResultsAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentNullException(nameof(query), $"{nameof(SirenService)}.{nameof(GetResultsAsync)}");

        try
        {
            HttpResponseMessage? response = await _apiHelper.GetAsync(_settings + "?q=" + query);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            SirenRoot? results = JsonConvert.DeserializeObject<SirenRoot>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            // Nettoyage des [NON-DIFFUSIBLE] via SirenProfile (SirenResult -> SirenResult)
            results.Results = _mapper.Map<List<SirenResult>>(results.Results);

            SirenResult result = results.Results.First();

            if (result != null && result.Finances != null)
            {
                IList<JToken> list = result.Finances;
                result.FinancesParAnnee = new List<SirenFinanceParAnnee>();

                foreach (JToken annee in list)
                {
                    result.FinancesParAnnee.Add(_mapper.Map<SirenFinanceParAnnee>(annee));
                }
            }

            return results;
        }
        catch
        {
            // On garde le même comportement que l’implémentation d’origine : on renvoie null.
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
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            SirenSiege? siege = result.Siege;

            return _mapper.Map<Siege>(siege);
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Dirigeant>?> GetDirigeantsAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            List<SirenDirigeant>? dirigeants = result.Dirigeants;

            return _mapper.Map<List<Dirigeant>>(dirigeants);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool?> IsFermeeAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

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
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            if (result == null)
                return null;

            CoordonneesPostales? coordonneesPostales = _mapper.Map<CoordonneesPostales>(result.Siege);

            return coordonneesPostales;
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Etablissement>?> GetEtablissementsAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            // Premier appel : par siren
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

            // Deuxième appel : par nom (comme dans l’implémentation d’origine, mais via IApiHelper)
            HttpResponseMessage? response = await _apiHelper.GetAsync(_settings + "?q=" + nom);

            if (response == null)
                return null;

            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();

            results = JsonConvert.DeserializeObject<SirenRoot>(responseBody);

            if (results == null || results.Results?.Count == 0)
                return null;

            result = results.Results.First(s => s.Siren == siren);

            if (result == null)
                return null;

            List<SirenEtablissement>? sirenEtablissements = result.MatchingEtablissements;

            if (sirenEtablissements == null)
                return null;

            List<Etablissement>? etablissements = _mapper.Map<List<Etablissement>>(sirenEtablissements);

            Etablissement? siege = etablissements.Find(e => e.EstSiege == true);

            if (siege == null)
            {
                etablissements.Insert(0, _mapper.Map<Siege>(result.Siege));
            }
            else
            {
                etablissements.Remove(siege);
                etablissements.Insert(0, siege);
            }

            return etablissements;
        }
        catch
        {
            return null;
        }
    }

    public async Task<Societe?> GetSocieteAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            Societe societe = _mapper.Map<Societe>(result);

            return societe;
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<FinanceParAnnee>?> GetFinancesAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

        try
        {
            SirenRoot? results = await GetResultsAsync(siren, cancellationToken);
            SirenResult? result = results?.Results?.First(s => s.Siren == siren);

            Societe societe = _mapper.Map<Societe>(result);

            if (societe == null)
                return null;

            return societe.Finances;
        }
        catch
        {
            return null;
        }
    }

    public async Task<EffectifSalarie?> GetEffectifAsync(string siren, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(siren))
            throw new ArgumentNullException(nameof(siren), $"{nameof(SirenService)}.{nameof(GetSiegeAsync)}");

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
