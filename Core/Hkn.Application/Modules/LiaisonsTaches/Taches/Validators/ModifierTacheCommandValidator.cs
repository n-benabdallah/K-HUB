using FluentValidation;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Enums;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Features;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Validators;
public class ModifierTacheCommandValidator : AbstractValidator<ModifierTacheCommand>
{
    public ModifierTacheCommandValidator()
    {
        RuleFor(command => command.Tache.Id)
            .NotEmpty()
            .WithMessage("L'Id n'est pas renseigné.");

        RuleFor(command => command.Tache.Type)
            .IsInEnum()
            .WithMessage("Ce type n'existe pas.");

        RuleFor(command => command.Tache.Categorie)
            .IsInEnum()
            .WithMessage("Cette catégorie n'existe pas.");

        RuleFor(command => command.Tache.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Tache.Criticite)
            .IsInEnum()
            .WithMessage("Ce niveau de criticité n'existe pas.");

        RuleFor(command => command.Tache.FinTraitementDate)
            .GreaterThan(command => command.Tache.DebutTraitementDate)
            .WithMessage("La date de début de traitement doit être inférieure à la date de fin.");

        RuleFor(command => command.Tache.PublicationDate)
            .NotNull()
            .When(command => command.Tache.Statut == TacheStatut.EnAttente || command.Tache.Statut == TacheStatut.Termine)
            .WithMessage("Une tâche en attente ou terminée doit être publiée au préalable.");

        RuleFor(command => command.Tache.PublicationDate)
            .Null()
            .When(command => command.Tache.Statut == TacheStatut.Brouillon)
            .WithMessage("Un brouillon ne peut pas avoir de date de publication.");

    }
}
