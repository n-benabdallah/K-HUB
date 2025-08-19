using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.CoucheCompta.Services;

public partial class ComptaService : IComptaService
{
    private readonly ILogger<ComptaService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public ComptaService(
        ILogger<ComptaService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }
}
