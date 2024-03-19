using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Notes.Services;
using Hkn.Domain.Modules.Notes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Notes.Features;
public class RestituerNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestituerNoteCommand, Note>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ILiaisonsNotesService liaisonsNotesService, INotesService notesService, IHokenDbContext context)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(RestituerNoteCommand request, CancellationToken cancellationToken)
        {
            LiaisonNote liaisonNote = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);

            Note note = await _notesServices
                .RestoreNoteAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
