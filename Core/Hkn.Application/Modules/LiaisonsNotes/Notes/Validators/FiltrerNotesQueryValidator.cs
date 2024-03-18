using FluentValidation;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Features;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Validators;
public class FiltrerNotesQueryValidator : AbstractValidator<FiltrerNotesQuery>
{
    public FiltrerNotesQueryValidator()
    {
        RuleFor(command => command.Filtre.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Filtre.Criticite)
            .IsInEnum()
            .WithMessage("Ce niveau de criticité n'existe pas.");

        RuleFor(command => command.Filtre.Visibilite)
            .IsInEnum()
            .WithMessage("Ce niveau de visibilité n'existe pas.");

        RuleFor(command => command.Filtre.IntervalleDateDebut)
            .LessThan(command => command.Filtre.IntervalleDateFin)
            .WithMessage("La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
