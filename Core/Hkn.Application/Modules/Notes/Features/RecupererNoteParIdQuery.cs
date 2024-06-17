using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteParIdQuery : IRequest<LienNote>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteParIdQuery, LienNote>
    {
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;

        public Handler(ILiensNotesService liensNotesService, INotesService notesServices)
        {
            _liensNotesServices = liensNotesService;
            _notesServices = notesServices;
        }

        public async Task<LienNote> Handle(RecupererNoteParIdQuery request, CancellationToken cancellationToken)
        {
            LienNote lien = await _liensNotesServices.GetLienNoteByIdAsync(request.Id, cancellationToken);

            lien.Note = await _notesServices.GetNoteByIdAsync(lien.ModuleId, cancellationToken);

            return lien;
        }
    }
}
