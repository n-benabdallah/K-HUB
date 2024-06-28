using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurTelephoneCommandValidator : AbstractValidator<AjouterInterlocuteurTelephoneCommand>
{
    public AjouterInterlocuteurTelephoneCommandValidator()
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
            .WithMessage("Un téléphone doit avoir un libellé d'au moins 3 caractères.");
    }
}
