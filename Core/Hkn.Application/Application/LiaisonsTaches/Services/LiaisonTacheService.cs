using System.Linq;
using AutoMapper;
using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Application.LiaisonsTaches.Services;
public class LiaisonTacheService : ILiaisonTacheService
{
    private readonly ILogger<LiaisonTacheService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;
    public LiaisonTacheService(
        ILogger<LiaisonTacheService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}

