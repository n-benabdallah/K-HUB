using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Modules.Notes.Enums;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class CreerNoteCommand : IRequest<Note>
{
    //public required Note Note { get; set; }
    public required NoteStatutEnum Statut { get; set; } = NoteStatutEnum.Brouillon;
    public required NoteCriticiteEnum Criticite { get; set; } = NoteCriticiteEnum.Normal;
    public required NoteVisibiliteEnum Visibilite { get; set; } = NoteVisibiliteEnum.General;
    public required string? Commentaire { get; set; }
 
    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices
                .CreateNoteAsync(
                    request,
                    cancellationToken);

            return note;
        }
    }
}
