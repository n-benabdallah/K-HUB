using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(RecupererNoteCommand request, CancellationToken cancellationToken)
        {

            List<Note> notes = await _notesServices
                .GetNotesAsync(
                    new Filtre() { Id = request.Id },
                    cancellationToken); ;

            Console.WriteLine(notes);

            if (notes.Count == 0)
            {
                throw new ArgumentException(
                     "Aucune note ne possède cet Id.");
            }

            return notes[0];
        }

    }
}
