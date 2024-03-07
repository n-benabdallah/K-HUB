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
public class FiltrerNotesCommand : IRequest<List<Note>>
{
    public required Filtre Filtre { get; set; } 
    //public required Note Note { get; set; }

    public class Handler : IRequestHandler<FiltrerNotesCommand, List<Note>>
    {
        

        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<List<Note>> Handle (FiltrerNotesCommand request, CancellationToken cancellationToken)
        {

            List<Note> liste = await _notesServices
                .FilterNotesAsync(
                    request.Filtre,
                    cancellationToken); ;

            return liste;
        }

    }
}
