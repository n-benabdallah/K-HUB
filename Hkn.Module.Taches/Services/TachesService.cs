using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Taches.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Taches.Services;

public class TachesService : ITachesService
{
    private readonly ILogger<TachesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public TachesService(
        ILogger<TachesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
