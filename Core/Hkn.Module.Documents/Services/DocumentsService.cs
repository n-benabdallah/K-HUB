using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Documents.Interfaces;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Documents.Services;

public class DocumentsService : IDocumentsService
{
    private readonly ILogger<DocumentsService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public DocumentsService(
        ILogger<DocumentsService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

}
