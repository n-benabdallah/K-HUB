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

    // Liaison Note
    public required Guid CreateurId { get; set; } = new Guid();
    public required LiaisonNoteCoucheMetier CoucheMetier { get; set; }
    public required Guid CoucheMetierId { get; set; }
    public required LiaisonNoteExterneSysteme ExterneSysteme { get; set; } = LiaisonNoteExterneSysteme.ModuleNotes;

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(INotesService notesService, IHokenDbContext context, IMapper mapper, ILiaisonsNotesService liaisonNotesService, ILiaisonsTachesService liaisonsTachesService)
        {
            _notesServices = notesService;
            _context = context;
            _mapper = mapper;
            _liaisonsNotesServices = liaisonNotesService;
            _liaisonsTachesServices = liaisonsTachesService;
        }

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        { 
            if (request.CoucheMetier == LiaisonNoteCoucheMetier.Tache && request.CoucheMetierId != Guid.Empty)
            {
                LiaisonTache liaisonTache = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.CoucheMetierId, cancellationToken);
                if (liaisonTache.EstSupprime)
                {
                    throw new ArgumentException("On ne peut pas ajouter une note à une tâche supprimée.");
                }
            }
            
            LiaisonNote dtoLiaison = _mapper.Map<LiaisonNote>(request);

            LiaisonNote liaison = await _liaisonsNotesServices
                 .CreateLiaisonNoteAsync(
                     dtoLiaison,
                     cancellationToken
                 );

            Note dtoNote = _mapper.Map<Note>(request);
            dtoNote.Id = liaison.Id;

            if (dtoNote.Statut == NoteStatut.Publie)
            {
                dtoNote.PublicationDate = DateTime.Now;
            }

            Note note = await _notesServices
                .CreateNoteAsync(
                    dtoNote,
                    cancellationToken);

            liaison.ExterneSystemeId = note.ExterneId;

            await _liaisonsNotesServices
                 .UpdateLiaisonNoteAsync(
                     liaison,
                     cancellationToken
                 );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
