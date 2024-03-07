using FluentValidation;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Notes.Validators;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class ModifierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<ModifierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;
        private readonly IValidator<ModifierNoteCommand> _validator;

        public Handler(INotesService notesService, IHokenDbContext context, IValidator<ModifierNoteCommand> validator)
        {
            _notesServices = notesService;
            _context = context;
            _validator = validator;
        }

        public async Task<Note> Handle(ModifierNoteCommand request, CancellationToken cancellationToken)
        {
            //_validator.ValidateAndThrow(request);

            Note dto = request.Note;

            if(dto.Statut == NoteStatut.Publie && dto.PublicationDate == null)
            {
                dto.PublicationDate = DateTime.UtcNow;
            }

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
