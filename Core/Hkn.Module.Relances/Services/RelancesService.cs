using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Relances.Services;

public class RelancesService : IRelancesService
{
    private readonly ILogger<RelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public RelancesService(
        ILogger<RelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
}
