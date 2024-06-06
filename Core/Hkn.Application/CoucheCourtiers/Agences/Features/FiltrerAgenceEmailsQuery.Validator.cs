using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceEmailsQueryValidator : AbstractValidator<FiltrerAgenceEmailsQuery>
{
    public FiltrerAgenceEmailsQueryValidator()
    {
        RuleFor(command => command.Filtre.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction d'email n'existe pas.");
    }
}
