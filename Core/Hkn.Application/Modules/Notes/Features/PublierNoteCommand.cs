using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class PublierNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<PublierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context, ILiaisonsNotesService liaisonsNotesServices)
        {
            _notesServices = notesService;
            _liaisonsNotesServices = liaisonsNotesServices;
            _context = context;
        }

        public async Task<Note> Handle(PublierNoteCommand request, CancellationToken cancellationToken)
        {
            LiaisonNote liaison = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteIdAsync(liaison.ExterneSystemeId, cancellationToken);

            dto.Statut = NoteStatut.Publie;
            //dto.PublicationDate = DateTime.Now;

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
