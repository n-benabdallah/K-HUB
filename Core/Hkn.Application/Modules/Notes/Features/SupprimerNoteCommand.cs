using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class SupprimerNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<SupprimerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(SupprimerNoteCommand request, CancellationToken cancellationToken)
        {

            Note note = await _notesServices
                .DeleteNoteAsync(
                    request.Note,
                    cancellationToken);

            return note;
        }
    }
}
