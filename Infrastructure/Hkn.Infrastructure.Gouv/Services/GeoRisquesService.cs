using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService : IRisquesGeographiquesService
    {
        private readonly ILogger<GeoRisquesService> _logger;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        public GeoRisquesService(
            ILogger<GeoRisquesService> logger,
            IMapper mapper,
            HttpClient httpClient)
        {
            _logger = logger;
            _mapper = mapper;
            _httpClient = httpClient;
        }
    }
}
