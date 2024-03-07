using FluentValidation;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;

namespace Hkn.Application.Modules.Notes.Validators;
public class ModifierNoteCommandValidator : AbstractValidator<ModifierNoteCommand>
{
    public ModifierNoteCommandValidator()
    {
        RuleFor(command => command.Note.Id)
            .NotEmpty()
            .WithMessage("L'Id n'est pas renseigné.");

        RuleFor(command => command)
            .Must(c => c.Note.PublicationDate != null)
            .When(c => c.Note.Statut == NoteStatut.Publie)
            .WithMessage("Impossible de passer en publier sans date de publication.");

        //RuleFor(command => command.Statut)
        //    .Equal(NoteStatut.Brouillon)
        //    .WithMessage("Impossible de modifier une note brouillon.");
    }
}