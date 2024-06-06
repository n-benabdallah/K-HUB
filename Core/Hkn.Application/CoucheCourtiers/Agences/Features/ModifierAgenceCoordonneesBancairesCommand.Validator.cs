using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceCoordonneesBancairesCommandValidator : AbstractValidator<ModifierAgenceCoordonneesBancairesCommand>
{
    public ModifierAgenceCoordonneesBancairesCommandValidator()
    {
        RuleFor(command => command.CoordonneesBancaires.Bic)
            .Must(bic => bic != null ? bic.BicEstValide() : true)
            .WithMessage("Le bic entré n'est pas valide");

        RuleFor(command => command.CoordonneesBancaires.Iban)
            .Must(iban => iban != null ? iban.IbanEstValide() : true)
            .WithMessage("L'iban entré n'est pas valide");

        RuleFor(command => command.CoordonneesBancaires.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}
