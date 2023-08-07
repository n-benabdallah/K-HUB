using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Justificatifs.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Justificatifs.Services;

public class JustificatifsService : IJustificatifsService
{
    private readonly ILogger<JustificatifsService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public JustificatifsService(
        ILogger<JustificatifsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
