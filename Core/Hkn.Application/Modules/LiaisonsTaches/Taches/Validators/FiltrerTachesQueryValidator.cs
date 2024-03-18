using FluentValidation;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Features;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Validators;
public class FiltrerTachesQueryValidator : AbstractValidator<FiltrerTachesQuery>
{
    public FiltrerTachesQueryValidator()
    {
        RuleFor(command => command.Filtre.Type)
            .IsInEnum()
            .WithMessage("Ce type n'existe pas.");

        RuleFor(command => command.Filtre.Categorie)
            .IsInEnum()
            .WithMessage("Cette catégorie n'existe pas.");

        RuleFor(command => command.Filtre.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Filtre.Criticite)
            .IsInEnum()
            .WithMessage("Ce niveau de criticité n'existe pas.");
        RuleFor(command => command.Filtre.IntervalleDateDebut)
            .LessThan(command => command.Filtre.IntervalleDateFin)
            .WithMessage("La date de début de l'intervalle de publication doit être inférieure à la date de fin.");
        RuleFor(command => command.Filtre.DebutTraitementDate)
            .LessThan(command => command.Filtre.FinTraitementDate)
            .WithMessage("La date de début de l'intervalle de traitement doit être inférieure à la date de fin.");
    }
}
