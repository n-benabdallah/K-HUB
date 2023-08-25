using AutoMapper;
using GeoRisques;
using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService : IRisquesGeographiquesService
    {
        private readonly ILogger<GeoRisquesService> _logger;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;
        private readonly V1Client _client;
        private readonly GasparClient _gasparClient;

        public GeoRisquesService(
            ILogger<GeoRisquesService> logger,
            IMapper mapper,
            HttpClient httpClient,
            V1Client client,
            GasparClient gasparClient)
        {
            _logger = logger;
            _mapper = mapper;
            _httpClient = httpClient;
            _client = client;
            _gasparClient = gasparClient;
        }
    }
}
