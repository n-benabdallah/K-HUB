using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Documents.Interfaces;
using Hkn.Application.Modules.Documents.Models;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Core.Exceptions;
using Hkn.Domain.Modules.Documents.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.EntityFrameworkCore;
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

    public async Task<Document> CreateDocumentAsync(
        Document document, 
        CancellationToken cancellationToken = default)
    {
        DocumentEntity entity = _mapper.Map<DocumentEntity>(document);
        _ = await _context.Documents.AddAsync(entity, cancellationToken);

        return _mapper.Map<Document>(entity);
    }

    public async Task<IEnumerable<Document>> GetDocumentsAsync(
        bool includeCreatedBy = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<DocumentEntity> query = _context.Documents
            .OrderByDescending(x => x.CreationDate);

        if (includeCreatedBy)
        {
            //_ = query.Include(x => x.CreatedBy);
        }

        IEnumerable<DocumentEntity> entities = await query
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<List<Document>>(entities);
    }

    public async Task<Document> GetDocumentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        DocumentEntity? entity = await _context.Documents
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (entity == null)
            throw new NotFoundResourceException(id);

        Document note = _mapper.Map<Document>(entity);

        return note;
    }
}
