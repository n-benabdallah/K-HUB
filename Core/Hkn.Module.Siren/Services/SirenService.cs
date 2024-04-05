using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Siren.Interfaces;
using Hkn.Application.Modules.Siren.Models;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Siren.Services;
public class SirenService : ISirenService
{
    private readonly ILogger<SirenService> _logger;
    private readonly IMapper _mapper;

    public SirenService(ILogger<SirenService> logger, IMapper mapper)
    {
        _logger = logger;
        _mapper = mapper;
    }

    public Task<UniteLegale> GetUniteLegaleAsync(string siren, CancellationToken cancellationToken = default)
    {
        // test si vide

        // appel service gouv

        // transformation de données

        // retourne unite legale

        throw new NotImplementedException();
    }
}
