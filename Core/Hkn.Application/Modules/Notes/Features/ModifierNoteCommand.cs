using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Notes.Services;
using Hkn.Domain.Modules.Notes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Notes.Features;
public class ModifierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<ModifierNoteCommand, Note>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, ILiaisonsNotesService liaisonsNotesService, IHokenDbContext context)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(ModifierNoteCommand request, CancellationToken cancellationToken)
        {
            LiaisonNote liaisonNote = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Note.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);

            if (dto.Statut == NoteStatut.Publie && dto.PublicationDate == null)
            {
                dto.PublicationDate = DateTime.UtcNow;
            }

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
