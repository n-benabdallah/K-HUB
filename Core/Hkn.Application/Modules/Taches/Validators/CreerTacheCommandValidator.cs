using FluentValidation;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;

namespace Hkn.Application.Modules.Taches.Validators;
public class CreerTacheCommandValidator : AbstractValidator<CreerTacheCommand>
{
    public CreerTacheCommandValidator()
    {
        RuleFor(command => command.Statut)
            .NotEqual(TacheStatut.Termine)
            .WithMessage("Une nouvelle tâche ne peut pas être déjà terminée.");

        RuleFor(command => command.Statut)
            .NotEqual(TacheStatut.EnAttente)
            .WithMessage("Une nouvelle tâche ne peut pas être déjà en attente.");

        RuleFor(command => command.Titre)
            .NotNull()
            .WithMessage("Une tâche doit avoir un titre.");

        RuleFor(command => command.Titre)
            .NotEmpty()
            .WithMessage("Une tâche doit avoir un titre.");

        RuleFor(command => command.Type)
            .NotNull()
            .WithMessage("Une tâche doit avoir un type.");

        RuleFor(command => command.Categorie)
            .NotNull()
            .WithMessage("Une tâche doit avoir une catégorie.");

        RuleFor(command => command.Statut)
            .NotNull()
            .WithMessage("Une tâche doit avoir un statut.");

        RuleFor(command => command.Criticite)
            .NotNull()
            .WithMessage("Une tâche doit avoir un niveau de criticité.");

        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type n'existe pas.");

        RuleFor(command => command.Categorie)
            .IsInEnum()
            .WithMessage("Cette catégorie n'existe pas.");

        RuleFor(command => command.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Criticite)
            .IsInEnum()
            .WithMessage("Ce niveau de criticité n'existe pas.");
        /*
        RuleFor(command => command.PublicationDate)
            .NotNull()
            .When(command => command.Statut == Enums.TacheStatut.EnCours || command.Statut == Enums.TacheStatut.EnAttente || command.Statut == Enums.TacheStatut.Publie)
        */
    }
}
