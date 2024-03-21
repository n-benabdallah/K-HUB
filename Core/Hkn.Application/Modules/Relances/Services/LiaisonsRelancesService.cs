using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Modules.Relances.Services;
public class LiaisonsRelancesService : ILiaisonsRelancesService
{
    private readonly ILogger<LiaisonsRelancesService> _logger;
    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public LiaisonsRelancesService(
        ILogger<LiaisonsRelancesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
}
