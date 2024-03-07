using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class PublierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<PublierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(PublierNoteCommand request, CancellationToken cancellationToken)
        {
            request.Note.Statut = NoteStatut.Publie;

            Note note = await _notesServices
                .UpdateNoteAsync(
                    request.Note,
                    cancellationToken);

            //_ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
