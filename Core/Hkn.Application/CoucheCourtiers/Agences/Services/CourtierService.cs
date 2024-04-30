using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.CoucheCourtiers.Agences.Services;
public partial class CourtierService : ICourtierService
{
    private readonly ILogger<CourtierService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public CourtierService(
        ILogger<CourtierService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
