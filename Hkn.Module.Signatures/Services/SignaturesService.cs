using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Signatures.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Signatures.Services;

public class SignaturesService : ISignaturesService
{
    private readonly ILogger<SignaturesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public SignaturesService(
        ILogger<SignaturesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
