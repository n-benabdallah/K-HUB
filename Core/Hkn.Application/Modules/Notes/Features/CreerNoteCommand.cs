using AutoMapper;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using FluentValidation;
using Hkn.Application.Common.Interfaces;

namespace Hkn.Application.Modules.Notes.Features;
public class CreerNoteCommand : IRequest<Note>
{
    //public required Note Note { get; set; }
    public required NoteStatut Statut { get; set; } = NoteStatut.Brouillon;
    public required NoteCriticite Criticite { get; set; } = NoteCriticite.Normal;
    public required NoteVisibilite Visibilite { get; set; } = NoteVisibilite.General;
    public required string? Commentaire { get; set; }

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;


        public Handler(INotesService notesService, IHokenDbContext context, IMapper mapper)
        {
            _notesServices = notesService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        {
            // test Model.Is


            Note dto = _mapper.Map<Note>(request);



            if (dto.Statut == NoteStatut.Publie)
            {
                dto.PublicationDate = DateTime.Now;
            }

            Note note = await _notesServices
                .CreateNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
