using FluentValidation;
using Hkn.Application.Common.Validators;


namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurTelephoneCommandValidator : AbstractValidator<AjouterInterlocuteurTelephoneCommand>
{
    public ModifierInterlocuteurTelephoneCommandValidator()
    {
        RuleFor(command => command.NumeroTelephone)
            .Must(telephone => telephone != null ? telephone.TelephoneEstValide() : true)
            .WithMessage("Le numéro entré n'est pas valide");

        RuleFor(command => command.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction de telephone n'existe pas.");

        RuleFor(command => command.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Cette fonction d'email n'existe pas.");
    }
}
