using FluentValidation;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Taches.Enums;

namespace Hkn.Application.Modules.Relances.Validators;
public class CreerRelanceCommandValidator : AbstractValidator<CreerRelanceCommand>
{
    public CreerRelanceCommandValidator()
    {
        RuleFor(command => command.Message)
            .NotNull()
            .WithMessage("Une relance doit avoir un message.");

        RuleFor(command => command.DestinataireId)
            .NotNull()
            .WithMessage("Une relance doit avoir un destinataire.");

        RuleFor(command => command.FinDate)
            .NotNull()
            .WithMessage("Une relance doit avoir une date de fin.");

        RuleFor(command => command.Methode)
            .NotNull()
            .WithMessage("Une relance doit avoir une méthode.");

        RuleFor(command => command.CoucheMetierId)
            .NotNull()
            .WithMessage("Une relance doit avoir une couche métier.");

        RuleFor(command => command.Statut)
            .NotEqual(RelanceStatut.Termine)
            .WithMessage("Une nouvelle relance ne peut pas être déjà terminée.");

        RuleFor(command => command.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type n'existe pas.");

        RuleFor(command => command.Frequence)
            .IsInEnum()
            .WithMessage("Cette fréquence n'existe pas.");

        RuleFor(command => command.Methode)
            .IsInEnum()
            .WithMessage("Cette méthode n'existe pas.");

        RuleFor(command => command.DebutDate)
            .LessThanOrEqualTo(command => command.FinDate)
            .WithMessage("La date de début de relance doit être inférieure à la date de fin.");

        RuleFor(command => command.DebutDate)
            .NotNull()
            .When(command => command.EstAutomatique)
            .WithMessage("La date de début de relance doit être renseignée pour une relance automatique.");
    }
}
