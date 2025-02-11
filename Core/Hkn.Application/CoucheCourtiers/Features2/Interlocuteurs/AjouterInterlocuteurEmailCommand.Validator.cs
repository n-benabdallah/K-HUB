using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurEmailCommandValidator : AbstractValidator<AjouterInterlocuteurEmailCommand>
{
    public AjouterInterlocuteurEmailCommandValidator()
    {
        RuleFor(command => command.AdresseMail)
            .Must(email => email != null ? email.EmailEstValide() : true)
            .WithMessage("Le mail entré n'est pas valide");

        RuleFor(command => command.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction d'email n'existe pas.");

        RuleFor(command => command.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Un email doit avoir un libellé d'au moins 3 caractères.");
    }
}
