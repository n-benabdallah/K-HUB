using Ardalis.GuardClauses;
using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Common.Models.Sirene;
using Hkn.Infrastructure.Gouv.Models.Sirene;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Hkn.Infrastructure.Gouv.Services
{
    public class SirenService : ISireneService
    {
        private readonly ILogger<SirenService> _logger;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        public SirenService(
            ILogger<SirenService> logger,
            IMapper mapper,
            HttpClient httpClient)
        {
            _logger = logger;
            _mapper = mapper;
            _httpClient = httpClient;
        }

        public async Task<InformationsLegales> GetSirenInformationsAsync(
            int siren,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(siren.ToString().Length, nameof(siren), 9, 9);

            var result = await _httpClient.GetFromJsonAsync<Response>($"/entreprises/sirene/V3/siren/{siren}", cancellationToken);
            ArgumentNullException.ThrowIfNull(result);

            return _mapper.Map<InformationsLegales>(result.UniteLegale);
        }
    }
}
