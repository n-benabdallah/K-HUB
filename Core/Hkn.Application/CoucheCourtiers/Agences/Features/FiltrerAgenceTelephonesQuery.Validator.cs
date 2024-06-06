using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceTelephonesQueryValidator : AbstractValidator<FiltrerAgenceTelephonesQuery>
{
    public FiltrerAgenceTelephonesQueryValidator()
    {
        RuleFor(command => command.Filtre.NumeroTelephone)
            .Must(telephone => telephone != null ? telephone.TelephoneEstValide() : true)
            .WithMessage("Le numéro entré n'est pas valide");

        RuleFor(command => command.Filtre.Fonction)
            .IsInEnum()
            .WithMessage("Cette fonction de telephone n'existe pas.");
    }
}
