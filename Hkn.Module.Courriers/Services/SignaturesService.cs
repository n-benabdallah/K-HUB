using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Courriers.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Courriers.Services;

public class CourriersService : ICourriersService
{
    private readonly ILogger<CourriersService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public CourriersService(
        ILogger<CourriersService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
