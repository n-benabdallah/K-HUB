using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceEmailCommandValidator : AbstractValidator<ModifierAgenceEmailCommand>
{
    public ModifierAgenceEmailCommandValidator()
    {
        RuleFor(command => command.Email.AdresseMail)
            .Must(email => email != null ? email.EmailEstValide() : true)
            .WithMessage("Le mail entré n'est pas valide");

        RuleFor(command => command.Email.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction d'email n'existe pas.");

        RuleFor(command => command.Email.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Cette fonction d'email n'existe pas.");
    }
}
