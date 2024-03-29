using AutoMapper;
using MediatR;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Notes.Features;
public class CreerNoteCommand : IRequest<Note>
{
    public required NoteStatut Statut { get; set; } = NoteStatut.Brouillon;
    public required NoteCriticite Criticite { get; set; } = NoteCriticite.Normal;
    public required NoteVisibilite Visibilite { get; set; } = NoteVisibilite.General;
    public required string? Commentaire { get; set; }

    // Lien Note
    public required Guid CreateurId { get; set; } = new Guid();
    public required LienNoteCoucheMetier CoucheMetier { get; set; }
    public required Guid CoucheMetierId { get; set; }
    public required LienNoteModule Module { get; set; } = LienNoteModule.ModuleNotes;

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly ILiensTachesService _liensTachesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(INotesService notesService, IHokenDbContext context, IMapper mapper, ILiensNotesService lienNotesService, ILiensTachesService liensTachesService)
        {
            _notesServices = notesService;
            _context = context;
            _mapper = mapper;
            _liensNotesServices = lienNotesService;
            _liensTachesServices = liensTachesService;
        }

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        { 
            if (request.CoucheMetier == LienNoteCoucheMetier.Tache && request.CoucheMetierId != Guid.Empty)
            {
                LienTache lienTache = await _liensTachesServices.GetLienTacheIdAsync(request.CoucheMetierId, cancellationToken);
                if (lienTache.EstSupprime)
                {
                    throw new ArgumentException("On ne peut pas ajouter une note à une tâche supprimée.");
                }
            }
            
            LienNote dtoLien = _mapper.Map<LienNote>(request);

            LienNote lien = await _liensNotesServices
                 .CreateLienNoteAsync(
                     dtoLien,
                     cancellationToken
                 );

            Note dtoNote = _mapper.Map<Note>(request);
            dtoNote.Id = lien.Id;

            if (dtoNote.Statut == NoteStatut.Publie)
            {
                dtoNote.PublicationDate = DateTime.Now;
            }

            Note note = await _notesServices
                .CreateNoteAsync(
                    dtoNote,
                    cancellationToken);

            lien.ModuleId = note.ModuleId;

            await _liensNotesServices
                 .UpdateLienNoteAsync(
                     lien,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
