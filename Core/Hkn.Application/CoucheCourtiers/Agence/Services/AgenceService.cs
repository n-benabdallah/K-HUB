using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agence.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.CoucheCourtiers.Agence.Services;
public class AgenceService : IAgenceService
{
    private readonly ILogger<AgenceService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public AgenceService(
        ILogger<AgenceService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
}
