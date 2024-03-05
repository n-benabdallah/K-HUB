using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.Extensions.Logging;

namespace Hkn.Module.Notes;
public class NotesService : INotesService
{
    private readonly ILogger<NotesService> _logger;

    private readonly IHokenDbContext _context;
    private readonly IMapper _mapper;

    public NotesService(
        ILogger<NotesService> logger,
        IHokenDbContext context,
        IMapper mapper)
    {
        _logger = logger;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Note> CreateNoteAsync(Note note, CancellationToken cancellationToken = default)
    {
        NoteEntity entity = _mapper.Map<NoteEntity>(note);
        _ = await _context.Notes.AddAsync(entity, cancellationToken);

        _ = await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<Note>(entity);
    }

}
