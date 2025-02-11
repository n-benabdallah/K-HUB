using FluentValidation;
using Hkn.Application.CoucheCourtiers.Features.Agences;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class ModifierInterlocuteurCommandValidator : AbstractValidator<ModifierInterlocuteurCommand>
{
    public ModifierInterlocuteurCommandValidator()
    {
        RuleFor(command => command.Interlocuteur.Nom)
            .NotEmpty()
            .WithMessage("Un interlocuteur doit avoir un nom.");

        RuleFor(command => command.Interlocuteur.Prenom)
            .NotEmpty()
            .WithMessage("Un interlocuteur doit avoir un prénom.");

        RuleFor(command => command.Interlocuteur.Role)
            .IsInEnum()
            .WithMessage("Ce type de role n'existe pas.");

        RuleFor(command => command.Interlocuteur.Civilite)
            .IsInEnum()
            .WithMessage("Ce type de civilité n'existe pas.");

        RuleFor(command => command.Interlocuteur.Statut)
            .IsInEnum()
            .WithMessage("Ce type de statut n'existe pas.");
    }
}
