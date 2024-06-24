using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class CreerInterlocuteurCommandValidator : AbstractValidator<AjouterInterlocuteurCommand>
{
    public CreerInterlocuteurCommandValidator()
    {
        RuleFor(command => command.Nom)
            .NotEmpty()
            .WithMessage("Un interlocuteur doit avoir un nom.");

        RuleFor(command => command.Prenom)
            .NotEmpty()
            .WithMessage("Un interlocuteur doit avoir un prénom.");
    }
}
