using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceTelephoneCommandValidator : AbstractValidator<ModifierAgenceTelephoneCommand>
{
    public ModifierAgenceTelephoneCommandValidator()
    {
        RuleFor(command => command.Telephone.NumeroTelephone)
            .Must(telephone => telephone != null ? telephone.TelephoneEstValide() : true)
            .WithMessage("Le numéro entré n'est pas valide");

        RuleFor(command => command.Telephone.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction de telephone n'existe pas.");

        RuleFor(command => command.Telephone.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Cette fonction d'email n'existe pas.");
    }
}
