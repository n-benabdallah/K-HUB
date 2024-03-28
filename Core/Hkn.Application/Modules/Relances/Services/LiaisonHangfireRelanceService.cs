using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiaisonHangfireRelanceService : ILiaisonHangfireRelanceService
{
    private readonly ILogger<LiaisonHangfireRelanceService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    private readonly IRelancesService _relancesService;

    public LiaisonHangfireRelanceService(
        ILogger<LiaisonHangfireRelanceService> logger,
        IHokenDbContext context,
        IMapper mapper,
        IRelancesService relancesService)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
        _relancesService = relancesService;
    }
}
