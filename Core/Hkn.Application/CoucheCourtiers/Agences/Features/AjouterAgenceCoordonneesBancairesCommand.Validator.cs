using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceCoordonneesBancairesCommandValidator : AbstractValidator<AjouterAgenceCoordonneesBancairesCommand>
{
    public AjouterAgenceCoordonneesBancairesCommandValidator()
    {
        RuleFor(command => command.Bic)
            .Must(bic => bic != null ? bic.BicEstValide() : true)
            .WithMessage("Le bic entré n'est pas valide");

        RuleFor(command => command.Iban)
            .Must(iban => iban != null ? iban.IbanEstValide() : true)
            .WithMessage("L'iban entré n'est pas valide");

        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}
