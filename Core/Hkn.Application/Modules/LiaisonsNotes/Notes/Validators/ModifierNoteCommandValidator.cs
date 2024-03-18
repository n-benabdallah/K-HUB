using FluentValidation;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Features;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Validators;
public class ModifierNoteCommandValidator : AbstractValidator<ModifierNoteCommand>
{
    public ModifierNoteCommandValidator()
    {
        RuleFor(command => command.Note.Id)
            .NotEmpty()
            .WithMessage("L'Id n'est pas renseigné.");

        RuleFor(command => command.Note.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Note.PublicationDate)
            .Null()
            .When(command => command.Note.Statut == NoteStatut.Brouillon)
            .WithMessage("Un brouillon ne peut pas avoir de date de publication.");

        RuleFor(command => command.Note.Criticite)
            .IsInEnum()
            .WithMessage("Ce niveau de criticité n'existe pas.");

        RuleFor(command => command.Note.Visibilite)
            .IsInEnum()
            .WithMessage("La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
